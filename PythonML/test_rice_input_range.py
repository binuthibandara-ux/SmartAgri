
from tensorflow import keras
import numpy as np
from PIL import Image

model = keras.models.load_model("models/disease_model.keras")

image_path = "test_rice.jpg"

image = Image.open(image_path).convert("RGB")
image = image.resize((224, 224))

image_array = np.array(image, dtype=np.float32)
image_array = np.expand_dims(image_array, axis=0)

print("Before preprocessing:")
print("Minimum:", image_array.min())
print("Maximum:", image_array.max())

# Predict without external preprocessing
prediction = model.predict(image_array, verbose=0)

print("\nPrediction without external preprocessing:")
for i, probability in enumerate(prediction[0]):
    print(f"Class {i}: {probability * 100:.2f}%")

print("\nPredicted class index:", np.argmax(prediction[0]))
