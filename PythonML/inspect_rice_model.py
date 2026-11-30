
from tensorflow import keras

model = keras.models.load_model("models/disease_model.keras")

print("\nMODEL LAYERS:\n")

for layer in model.layers:
    print(layer.name, ":", layer.__class__.__name__)

print("\nMODEL INPUT:", model.input_shape)
print("MODEL OUTPUT:", model.output_shape)

print("\nMODEL SUMMARY:\n")
model.summary()
