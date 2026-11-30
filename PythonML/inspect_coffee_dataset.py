
import os
import numpy as np
from PIL import Image

BASE_DIR = r"C:\xampp\htdocs\Python\SmartAgri_ML\coffee-leaf-diseases"

image_path = os.path.join(BASE_DIR, "train", "images", "0.jpg")
mask_path = os.path.join(BASE_DIR, "train", "masks", "0.png")

# Load image and mask
image = Image.open(image_path)
mask = Image.open(mask_path)

print("IMAGE INFORMATION")
print("-----------------")
print("Image format:", image.format)
print("Image size:", image.size)
print("Image mode:", image.mode)

print("\nMASK INFORMATION")
print("----------------")
print("Mask format:", mask.format)
print("Mask size:", mask.size)
print("Mask mode:", mask.mode)

# Examine mask pixel values
mask_array = np.array(mask)

print("\nMASK PIXEL INFORMATION")
print("----------------------")
print("Array shape:", mask_array.shape)
print("Unique pixel values:", np.unique(mask_array)[:50])
print("Number of unique values:", len(np.unique(mask_array)))

# Check image-mask filename matching
image_files = {
    os.path.splitext(f)[0]
    for f in os.listdir(os.path.join(BASE_DIR, "train", "images"))
}

mask_files = {
    os.path.splitext(f)[0]
    for f in os.listdir(os.path.join(BASE_DIR, "train", "masks"))
}

print("\nFILE MATCHING")
print("-------------")
print("Matching filenames:", len(image_files & mask_files))
print("Images without masks:", len(image_files - mask_files))
print("Masks without images:", len(mask_files - image_files))
