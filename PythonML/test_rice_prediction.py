
import json
import numpy as np
from PIL import Image
from tensorflow import keras
from tensorflow.keras.applications.mobilenet_v2 import preprocess_input

model = keras.models.load_model("models/disease_model.keras")

with open("models/class_names.json", "r") as file:
    class_names = json.load(file)

image = Image.open("test_rice.jpg").convert("RGB")
image = image.resize((224, 224))

image_array = np.array(image, dtype=np.float32)
image_array = np.expand_dims(image_array, axis=0)

# Test 1: Raw image pixels
raw_predictions = model.predict(image_array, verbose=0)[0]

# Test 2: MobileNetV2 preprocessing
processed_image = preprocess_input(image_array.copy())
processed_predictions = model.predict(processed_image, verbose=0)[0]

print("\n--- RAW IMAGE PREDICTIONS ---")

for name, probability in zip(class_names, raw_predictions):
    print(f"{name}: {probability * 100:.2f}%")

print("\nRaw final prediction:", class_names[np.argmax(raw_predictions)])

print("\n--- PREPROCESSED IMAGE PREDICTIONS ---")

for name, probability in zip(class_names, processed_predictions):
    print(f"{name}: {probability * 100:.2f}%")

print("\nPreprocessed final prediction:",
      class_names[np.argmax(processed_predictions)])
