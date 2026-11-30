
from flask import Flask, request, jsonify
from tensorflow.keras.models import load_model
from tensorflow.keras.applications.mobilenet_v2 import preprocess_input
from PIL import Image
import numpy as np
import json
import os

app = Flask(__name__)

# Project paths
BASE_DIR = os.path.dirname(os.path.abspath(__file__))

MODEL_PATH = os.path.join(
    BASE_DIR,
    "Coffee_Classification",
    "coffee_disease_model.keras"
)

CLASS_PATH = os.path.join(
    BASE_DIR,
    "Coffee_Classification",
    "class_names.json"
)

# Image size used during training
IMG_SIZE = (224, 224)

# Load trained model
if not os.path.exists(MODEL_PATH):
    raise FileNotFoundError("Coffee disease model was not found.")

model = load_model(MODEL_PATH)

# Load class names in the original training order
with open(CLASS_PATH, "r") as file:
    CLASS_NAMES = json.load(file)

print("Coffee disease model loaded successfully!")
print("Classes:", CLASS_NAMES)


# Treatment and prevention advice
DISEASE_ADVICE = {
    "Leaf_Miner": {
        "treatment": (
            "Remove and safely dispose of heavily affected leaves. "
            "Consult a local agricultural officer about suitable control methods."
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


@app.route("/", methods=["GET"])
def home():
    return jsonify({
        "status": "success",
        "message": "Coffee Disease Detection API is running."
    })


@app.route("/predict", methods=["POST"])
def predict():

    try:

        # Check uploaded image
        if "image" not in request.files:
            return jsonify({
                "error": "No image was uploaded."
            }), 400

        file = request.files["image"]

        if file.filename == "":
            return jsonify({
                "error": "No image selected."
            }), 400

        # Read and prepare image
        image = Image.open(file.stream).convert("RGB")

        image = image.resize(IMG_SIZE)

        image_array = np.array(image, dtype=np.float32)

        image_array = np.expand_dims(image_array, axis=0)

        image_array = preprocess_input(image_array)

        # Predict disease
        predictions = model.predict(image_array, verbose=0)

        predicted_index = int(np.argmax(predictions[0]))

        disease = CLASS_NAMES[predicted_index]

        confidence = float(predictions[0][predicted_index])

        # Get treatment and prevention advice
        advice = DISEASE_ADVICE.get(
            disease,
            {
                "treatment": (
                    "Consult an agricultural officer for appropriate treatment."
                ),
                "prevention": (
                    "Monitor the crop regularly and maintain good field hygiene."
                )
            }
        )

        return jsonify({
            "predicted_disease": disease,
            "confidence": confidence,
            "treatment_advice": advice["treatment"],
            "prevention_advice": advice["prevention"]
        })

    except Exception as e:

        print("Prediction error:", str(e))

        return jsonify({
            "error": "Disease prediction failed."
        }), 500


if __name__ == "__main__":

    app.run(
        host="127.0.0.1",
        port=5001,
        debug=False
    )
