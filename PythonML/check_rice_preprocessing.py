from tensorflow import keras

model = keras.models.load_model("models/disease_model.keras")

print("\nChecking preprocessing layers...\n")

for layer in model.layers:
    print(layer.name, "-", layer.__class__.__name__)

print("\nChecking MobileNetV2 internal layers...\n")

base_model = model.get_layer("mobilenetv2_1.00_224")

for layer in base_model.layers[:8]:
    print(layer.name, "-", layer.__class__.__name__)

print("\nPreprocessing check completed.")
