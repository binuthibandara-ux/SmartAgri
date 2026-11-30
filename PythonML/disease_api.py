
from flask import Flask, request, jsonify
from flask_cors import CORS
from tensorflow import keras
from PIL import Image
from pathlib import Path
import numpy as np
import json
import io
import pandas as pd


# Find the CSV file in the same folder as disease_api.py
BASE_DIR = Path(__file__).resolve().parent

ADVICE_FILE = BASE_DIR / "rice_disease_advice.csv"

# Read the disease advice dataset
advice_df = pd.read_csv(ADVICE_FILE)

# Remove accidental spaces from disease names
advice_df["DiseaseName"] = advice_df["DiseaseName"].str.strip()

print("Rice disease advice dataset loaded successfully!")
print(advice_df[["DiseaseName", "TreatmentAdvice", "PreventionAdvice"]])

def get_disease_advice(disease_name):
    # Find the row matching the predicted disease
    result = advice_df[
        advice_df["DiseaseName"].str.lower()
        == disease_name.strip().lower()
    ]

    if result.empty:
        return {
            "treatment_advice": "Please consult an agricultural officer.",
            "prevention_advice": "Use healthy seeds and follow recommended field hygiene."
        }

    row = result.iloc[0]

    return {
        "treatment_advice": str(row["TreatmentAdvice"]),
        "prevention_advice": str(row["PreventionAdvice"])
    }

app = Flask(__name__)
CORS(app)

BASE_DIR = Path(__file__).resolve().parent
MODEL_PATH = BASE_DIR / "models" / "disease_model.keras"
CLASS_PATH = BASE_DIR / "models" / "class_names.json"

if not MODEL_PATH.exists():
    raise FileNotFoundError(f"Model not found: {MODEL_PATH}")

if not CLASS_PATH.exists():
    raise FileNotFoundError(f"Class names file not found: {CLASS_PATH}")

model = keras.models.load_model(MODEL_PATH)

with open(CLASS_PATH, "r", encoding="utf-8") as file:
    class_names = json.load(file)

print("Loaded model from:", MODEL_PATH.resolve())
print("Loaded classes from:", CLASS_PATH.resolve())
print("Number of class names:", len(class_names))
print("Model output shape:", model.output_shape)
print("Class names:", class_names)

if model.output_shape[-1] != len(class_names):
    raise ValueError(
        "Mismatch between model output classes and class_names.json"
    )


print("SmartAgri Rice Disease API")
print("Model loaded from:", MODEL_PATH)
print("Classes loaded:", class_names)
print("Number of output classes:", model.output_shape[-1])


@app.route("/", methods=["GET"])
def home():
    return jsonify({
        "message": "RICE_API_TEST_2026",
        "number_of_classes": len(class_names),
        "class_names": class_names
    })



@app.route("/predict", methods=["POST"])
def predict():
    if "image" not in request.files:
        return jsonify({
            "error": "Upload an image using the 'image' field."
        }), 400

    uploaded_file = request.files["image"]

    if not uploaded_file.filename:
        return jsonify({
            "error": "No image selected."
        }), 400

    try:
        image = Image.open(
            io.BytesIO(uploaded_file.read())
        ).convert("RGB")

        image = image.resize((224, 224))

        image_array = np.array(image, dtype=np.float32)
        image_array = np.expand_dims(image_array, axis=0)

        predictions = model.predict(image_array, verbose=0)[0]

        predicted_index = int(np.argmax(predictions))
        confidence = float(predictions[predicted_index])
        predicted_disease = class_names[predicted_index]

        # Get treatment and prevention advice from the CSV
        advice = get_disease_advice(predicted_disease)

        # Return prediction and advice to the C# application
        return jsonify({
            "success": True,
            "predicted_disease": predicted_disease,
            "confidence": round(confidence * 100, 2),
            "treatment_advice": advice["treatment_advice"],
            "prevention_advice": advice["prevention_advice"]
        })

    except Exception as error:
        app.logger.exception("Disease prediction failed")
        return jsonify({"error": str(error)}), 500


if __name__ == "__main__":
    app.run(host="127.0.0.1", port=5001, debug=False)
