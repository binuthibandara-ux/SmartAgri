
from flask import Flask, request, jsonify
import joblib
import pandas as pd
from pathlib import Path

app = Flask(__name__)

# Get project directory
BASE_DIR = Path(__file__).resolve().parent
MODEL_DIR = BASE_DIR / "Yield" / "models"

# Load Rice and Coffee models
rice_data = joblib.load(MODEL_DIR / "rice_yield_model.pkl")
coffee_data = joblib.load(MODEL_DIR / "coffee_yield_model.pkl")

rice_model = rice_data["model"]
coffee_model = coffee_data["model"]

rice_features = rice_data["features"]
coffee_features = coffee_data["features"]


@app.route("/", methods=["GET"])
def home():
    return jsonify({
        "message": "SmartAgri Combined Yield Prediction API is running",
        "supported_crops": ["Rice", "Coffee"]
    })


@app.route("/predict", methods=["POST"])
def predict_yield():
    try:
        data = request.get_json()

        if not data:
            return jsonify({
                "success": False,
                "message": "Please provide JSON data"
            }), 400

        crop = str(data.get("crop", "")).strip().lower()

        if crop == "rice":
            model = rice_model
            features = rice_features
            crop_name = "Rice"

        elif crop == "coffee":
            model = coffee_model
            features = coffee_features
            crop_name = "Coffee"

        else:
            return jsonify({
                "success": False,
                "message": "Please select Rice or Coffee"
            }), 400

        input_values = {}

        for feature in features:
            if feature not in data:
                return jsonify({
                    "success": False,
                    "message": f"Missing input: {feature}"
                }), 400

            input_values[feature] = float(data[feature])

        input_df = pd.DataFrame([input_values], columns=features)

        prediction = model.predict(input_df)[0]

        return jsonify({
            "success": True,
            "crop": crop_name,
            "predicted_yield": round(float(prediction), 2),
            "message": "Yield prediction completed successfully"
        })

    except (TypeError, ValueError) as error:
        return jsonify({
            "success": False,
            "message": str(error)
        }), 400

    except Exception as error:
        return jsonify({
            "success": False,
            "message": str(error)
        }), 500


if __name__ == "__main__":
    app.run(host="127.0.0.1", port=5002, debug=False)
