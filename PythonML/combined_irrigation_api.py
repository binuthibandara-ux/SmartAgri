
from flask import Flask, request, jsonify
import joblib
import pandas as pd
from pathlib import Path

app = Flask(__name__)

# --------------------------------------------------
# 1. PROJECT PATHS
# --------------------------------------------------

BASE_DIR = Path(__file__).resolve().parent
MODEL_DIR = BASE_DIR / "Irrigation" / "models"

RICE_MODEL_PATH = MODEL_DIR / "rice_irrigation_model.pkl"
COFFEE_MODEL_PATH = MODEL_DIR / "coffee_irrigation_model.pkl"


# --------------------------------------------------
# 2. LOAD TRAINED MODELS
# --------------------------------------------------

rice_model = joblib.load(RICE_MODEL_PATH)
coffee_model = joblib.load(COFFEE_MODEL_PATH)

print("Rice Irrigation Model Loaded Successfully!")
print("Coffee Irrigation Model Loaded Successfully!")


# --------------------------------------------------
# 3. HOME API
# --------------------------------------------------

@app.route("/", methods=["GET"])
def home():

    return jsonify({
        "success": True,
        "message": "SmartAgri Combined Irrigation API is running",
        "supported_crops": ["Rice", "Coffee"]
    })


# --------------------------------------------------
# 4. IRRIGATION PREDICTION API
# --------------------------------------------------

@app.route("/predict", methods=["POST"])
def predict_irrigation():

    try:

        data = request.get_json()

        if not data:
            return jsonify({
                "success": False,
                "message": "Please provide JSON input"
            }), 400

        # Get crop type
        crop = str(data.get("crop", "")).strip().lower()

        # Select model
        if crop == "rice":

            model = rice_model
            crop_name = "Rice"

        elif crop == "coffee":

            model = coffee_model
            crop_name = "Coffee"

        else:

            return jsonify({
                "success": False,
                "message": "Unsupported crop. Select Rice or Coffee."
            }), 400

        # --------------------------------------------------
        # INPUT FEATURES
        # --------------------------------------------------

        required_features = [
            "Soil_Moisture",
            "Temperature_C",
            "Humidity",
            "Rainfall_mm",
            "Crop_Growth_Stage"
        ]

        input_values = {}

        for feature in required_features:

            if feature not in data:

                return jsonify({
                    "success": False,
                    "message": f"Missing input: {feature}"
                }), 400

            input_values[feature] = data[feature]

        # Convert numeric inputs
        numeric_features = [
            "Soil_Moisture",
            "Temperature_C",
            "Humidity",
            "Rainfall_mm"
        ]

        for feature in numeric_features:
            input_values[feature] = float(input_values[feature])

        # Create DataFrame
        input_df = pd.DataFrame([input_values])

        # --------------------------------------------------
        # PREDICTION
        # --------------------------------------------------

        prediction = model.predict(input_df)[0]

        # Get probabilities if supported
        confidence = None

        if hasattr(model, "predict_proba"):

            probabilities = model.predict_proba(input_df)[0]
            confidence = round(float(max(probabilities)) * 100, 2)

        # --------------------------------------------------
        # RESPONSE
        # --------------------------------------------------

        return jsonify({

            "success": True,
            "crop": crop_name,
            "irrigation_need": str(prediction),
            "confidence": confidence,
            "message": "Irrigation prediction completed successfully"

        })

    except (TypeError, ValueError) as error:

        return jsonify({
            "success": False,
            "message": f"Invalid input: {str(error)}"
        }), 400

    except Exception as error:

        return jsonify({
            "success": False,
            "message": str(error)
        }), 500


# --------------------------------------------------
# 5. RUN FLASK API
# --------------------------------------------------

if __name__ == "__main__":

    app.run(
        host="127.0.0.1",
        port=5003,
        debug=False
    )
