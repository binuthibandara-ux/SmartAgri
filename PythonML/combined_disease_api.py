
from flask import Flask, request, jsonify
from tensorflow import keras
from tensorflow.keras.applications.mobilenet_v2 import preprocess_input
from PIL import Image, UnidentifiedImageError
from pathlib import Path
import numpy as np
import pandas as pd
import json

# --------------------------------------------------
# 1. FLASK APPLICATION
# --------------------------------------------------

app = Flask(__name__)

BASE_DIR = Path(__file__).resolve().parent

# --------------------------------------------------
# 2. MODEL PATHS
# --------------------------------------------------

RICE_MODEL_PATH = BASE_DIR / "models" / "disease_model.keras"
RICE_CLASS_PATH = BASE_DIR / "models" / "class_names.json"

COFFEE_MODEL_PATH = (
    BASE_DIR / "Coffee_Classification" / "coffee_disease_model.keras"
)

COFFEE_CLASS_PATH = (
    BASE_DIR / "Coffee_Classification" / "class_names.json"
)

RICE_ADVICE_PATH = BASE_DIR / "rice_disease_advice.csv"
COFFEE_ADVICE_PATH = BASE_DIR / "coffee_disease_advice.csv"

IMAGE_SIZE = (224, 224)

# --------------------------------------------------
# 3. CHECK REQUIRED FILES
# --------------------------------------------------

required_files = [
    RICE_MODEL_PATH,
    RICE_CLASS_PATH,
    COFFEE_MODEL_PATH,
    COFFEE_CLASS_PATH,
    RICE_ADVICE_PATH,
    COFFEE_ADVICE_PATH
]

for file_path in required_files:
    if not file_path.exists():
        raise FileNotFoundError(
            f"Required file not found: {file_path}"
        )

# --------------------------------------------------
# 4. LOAD RICE MODEL
# --------------------------------------------------

print("Loading Rice disease model...")

rice_model = keras.models.load_model(RICE_MODEL_PATH)

with open(RICE_CLASS_PATH, "r", encoding="utf-8") as file:
    rice_classes = json.load(file)

if rice_model.output_shape[-1] != len(rice_classes):
    raise ValueError("Rice model and class names do not match.")

print("Rice model loaded!")
print("Rice classes:", rice_classes)

# --------------------------------------------------
# 5. LOAD COFFEE MODEL
# --------------------------------------------------

print("Loading Coffee disease model...")

coffee_model = keras.models.load_model(COFFEE_MODEL_PATH)

with open(COFFEE_CLASS_PATH, "r", encoding="utf-8") as file:
    coffee_classes = json.load(file)

if coffee_model.output_shape[-1] != len(coffee_classes):
    raise ValueError("Coffee model and class names do not match.")

print("Coffee model loaded!")
print("Coffee classes:", coffee_classes)

# --------------------------------------------------
# 6. LOAD RICE ADVICE DATASET
# --------------------------------------------------

rice_advice_df = pd.read_csv(RICE_ADVICE_PATH)

rice_advice_df["DiseaseName"] = (
    rice_advice_df["DiseaseName"].astype(str).str.strip()
)

print("Rice advice dataset loaded!")

# --------------------------------------------------
# 7. LOAD COFFEE ADVICE DATASET
# --------------------------------------------------

coffee_advice_df = pd.read_csv(COFFEE_ADVICE_PATH)

coffee_advice_df["DiseaseName"] = (
    coffee_advice_df["DiseaseName"].astype(str).str.strip()
)

print("Coffee advice dataset loaded!")

# --------------------------------------------------
# 7. COFFEE DISEASE ADVICE
# --------------------------------------------------

COFFEE_ADVICE = {

    "Leaf_Miner": {
        "treatment": (
            "Remove and safely dispose of heavily affected leaves. "
            "Consult a local agricultural officer about suitable "
            "control methods."
        ),

        "prevention": (
            "Monitor leaves regularly, remove affected plant material, "
            "and maintain good field hygiene."
        )
    },

    "Rust": {
        "treatment": (
            "Remove severely affected leaves and seek local agricultural "
            "guidance about appropriate fungicide treatment."
        ),

        "prevention": (
            "Monitor plants regularly, improve airflow, avoid excessive "
            "leaf wetness, and maintain field hygiene."
        )
    }
}

# --------------------------------------------------
# 8. GET RICE DISEASE ADVICE
# --------------------------------------------------

def get_rice_advice(disease_name):

    result = rice_advice_df[
        rice_advice_df["DiseaseName"].str.lower()
        == disease_name.strip().lower()
    ]

    if result.empty:
        return {
            "treatment": "Please consult an agricultural officer.",
            "prevention": (
                "Use healthy seeds and follow recommended field hygiene."
            )
        }

    row = result.iloc[0]

    return {
        "treatment": str(row["TreatmentAdvice"]),
        "prevention": str(row["PreventionAdvice"])
    }

# --------------------------------------------------
# 9. GET COFFEE DISEASE ADVICE
# --------------------------------------------------

def get_coffee_advice(disease_name):

    return COFFEE_ADVICE.get(
        disease_name,
        {
            "treatment": (
                "Consult an agricultural officer for suitable treatment."
            ),
            "prevention": (
                "Monitor the crop regularly and maintain good field hygiene."
            )
        }
    )

# --------------------------------------------------
# 10. PREPARE IMAGE
# --------------------------------------------------

def prepare_image(uploaded_file):

    image = Image.open(uploaded_file).convert("RGB")

    image = image.resize(IMAGE_SIZE)

    image_array = np.array(image, dtype=np.float32)

    image_array = np.expand_dims(image_array, axis=0)

    return image_array

# --------------------------------------------------
# 11. HOME API
# --------------------------------------------------

@app.route("/", methods=["GET"])
def home():

    return jsonify({
        "status": "success",
        "message": "SmartAgri Combined Disease Detection API is running.",
        "supported_crops": ["Rice", "Coffee"],
        "rice_classes": rice_classes,
        "coffee_classes": coffee_classes
    })

# --------------------------------------------------
# 12. DISEASE PREDICTION API
# --------------------------------------------------

@app.route("/predict", methods=["POST"])
def predict():

    try:

        # Get crop name
        crop_name = request.form.get("crop", "").strip().lower()

        if crop_name not in ["rice", "coffee"]:
            return jsonify({
                "success": False,
                "error": "Please provide a valid crop name: Rice or Coffee."
            }), 400

        # Check uploaded image
        if "image" not in request.files:
            return jsonify({
                "success": False,
                "error": "No image was uploaded."
            }), 400

        uploaded_file = request.files["image"]

        if not uploaded_file.filename:
            return jsonify({
                "success": False,
                "error": "No image selected."
            }), 400

        # Prepare image
        image_array = prepare_image(uploaded_file)

        # Select correct model
        if crop_name == "rice":

            selected_model = rice_model
            selected_classes = rice_classes
            advice_function = get_rice_advice

            # Rice model already contains preprocessing.
            # Do not apply preprocess_input() again.

        else:

            selected_model = coffee_model
            selected_classes = coffee_classes
            advice_function = get_coffee_advice

            # Coffee preprocessing must match its training pipeline.
            # This currently assumes Coffee model expects raw 0-255 pixels.
            # Verify this against the Coffee model before relying on it.

        print("\n--------------------------------")
        print("SMARTAGRI RICE API VERSION 2026 TEST 002")
        print("Crop:", crop_name)
        print("Image shape:", image_array.shape)
        print("Image range:", image_array.min(), image_array.max())
        print("--------------------------------")

        # Predict
        predictions = selected_model.predict(
            image_array,
            verbose=0
        )[0]

        predicted_index = int(np.argmax(predictions))

        predicted_disease = selected_classes[predicted_index]

        confidence = float(predictions[predicted_index]) * 100

        # Get advice
        advice = advice_function(predicted_disease)

        print("Predicted disease:", predicted_disease)
        print("Confidence:", round(confidence, 2), "%")

        return jsonify({
            "success": True,
            "crop": crop_name.capitalize(),
            "predicted_disease": predicted_disease,
            "confidence": round(confidence, 2),
            "treatment_advice": advice["treatment"],
            "prevention_advice": advice["prevention"]
        })

    except (UnidentifiedImageError, OSError):
        return jsonify({
            "success": False,
            "error": "The uploaded file is not a valid image."
        }), 400

    except Exception as error:

        app.logger.exception("Disease prediction failed")

        return jsonify({
            "success": False,
            "error": str(error)
        }), 500

# --------------------------------------------------
# 13. RUN FLASK API
# --------------------------------------------------

if __name__ == "__main__":

    print("\nSmartAgri Combined Disease Detection API")

    print("Rice and Coffee models are ready.")

    app.run(
        host="127.0.0.1",
        port=5001,
        debug=False
    )
