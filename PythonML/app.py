
from flask import Flask, request, jsonify
import pandas as pd
import joblib
from pathlib import Path
import numpy as np

app = Flask(__name__)

# Load the existing crop recommendation model
BASE_DIR = Path(__file__).resolve().parent

crop_saved = joblib.load(BASE_DIR / "crop_model.pkl")
crop_model = crop_saved["model"]
crop_features = crop_saved["features"]

# Load the separate yield prediction model
yield_saved = joblib.load(BASE_DIR / "yield_model.pkl")
yield_model = yield_saved["model"]
yield_features = yield_saved["features"]


@app.route("/", methods=["GET"])
def home():
    return jsonify({
        "message": "SmartAgri Python API is running"
    })


# Existing Crop AI endpoint
@app.route("/predict", methods=["POST"])
def predict():
    try:
        data = request.get_json(silent=True)

        if not data:
            return jsonify({"error": "No input received"}), 400

        for feature in crop_features:
            if feature not in data:
                return jsonify({
                    "error": f"Missing input: {feature}"
                }), 400

        input_data = pd.DataFrame(
            [[float(data[f]) for f in crop_features]],
            columns=crop_features
        )

        crop = crop_model.predict(input_data)[0]

        confidence = None
        if hasattr(crop_model, "predict_proba"):
            probabilities = crop_model.predict_proba(input_data)[0]
            confidence = round(float(max(probabilities)) * 100, 2)

        return jsonify({
            "recommended_crop": str(crop),
            "confidence": confidence
        })

    except (ValueError, TypeError):
        return jsonify({"error": "Inputs must be valid numbers"}), 400

    except Exception:
        app.logger.exception("Crop prediction error")
        return jsonify({"error": "Prediction failed"}), 500


# New Yield Prediction endpoint
@app.route("/predict-yield", methods=["POST"])
def predict_yield():
    try:
        data = request.get_json(silent=True)

        if not data:
            return jsonify({"error": "No input received"}), 400

        for feature in yield_features:
            if feature not in data:
                return jsonify({
                    "error": f"Missing input: {feature}"
                }), 400

        input_data = pd.DataFrame(
            [[float(data[f]) for f in yield_features]],
            columns=yield_features
        )

        # Prediction from the full Random Forest
        predicted_yield = float(
            yield_model.predict(input_data)[0]
        )

        # Predictions from individual trees
        tree_predictions = [
            float(tree.predict(input_data)[0])
            for tree in yield_model.estimators_
        ]

        # Standard deviation shows variation between trees
      

        prediction_std = float(np.std(tree_predictions))

        # Illustrative uncertainty score, not a calibrated confidence
        if abs(predicted_yield) > 1e-9:
            uncertainty_percent = (
                prediction_std / abs(predicted_yield)
            ) * 100

            confidence_score = max(
                0.0,
                min(100.0, 100.0 - uncertainty_percent)
            )
        else:
            confidence_score = None

        return jsonify({
            "predicted_yield": round(predicted_yield, 2),
            "confidence_score": (
                round(confidence_score, 2)
                if confidence_score is not None
                else None
            )
        })

    except (ValueError, TypeError):
        return jsonify({
            "error": "Inputs must be valid numbers"
        }), 400

    except Exception:
        app.logger.exception("Yield prediction error")
        return jsonify({
            "error": "Yield prediction failed"
        }), 500


   # Load the trained irrigation model
irrigation_model = joblib.load(
    BASE_DIR / "irrigation_model.pkl"
)


# Irrigation Prediction endpoint
@app.route("/predict_irrigation", methods=["POST"])
def predict_irrigation():
    try:
        data = request.get_json(silent=True)

        if not data:
            return jsonify({
                "error": "No input data provided"
            }), 400

        required_fields = [
            "Soil_Moisture",
            "Temperature_C",
            "Humidity",
            "Rainfall_mm",
            "Crop_Growth_Stage"
        ]

        for field in required_fields:
            if field not in data:
                return jsonify({
                    "error": f"Missing field: {field}"
                }), 400

        input_data = pd.DataFrame([{
            "Soil_Moisture": float(data["Soil_Moisture"]),
            "Temperature_C": float(data["Temperature_C"]),
            "Humidity": float(data["Humidity"]),
            "Rainfall_mm": float(data["Rainfall_mm"]),
            "Crop_Growth_Stage": str(data["Crop_Growth_Stage"])
        }])

        prediction = irrigation_model.predict(input_data)[0]

        return jsonify({
            "irrigation_need": str(prediction)
        })

    except (ValueError, TypeError):
        return jsonify({
            "error": "Invalid input values"
        }), 400

    except Exception:
        app.logger.exception("Irrigation prediction failed")
        return jsonify({
            "error": "Unable to predict irrigation need"
        }), 500 

if __name__ == "__main__":
    app.run(
        host="127.0.0.1",
        port=5000,
        debug=False
    )

    
