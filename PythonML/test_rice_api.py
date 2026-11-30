
import requests

url = "http://127.0.0.1:5001/predict"

image_path = "test_rice.jpg"

with open(image_path, "rb") as image_file:

    files = {
        "image": (
            "test_rice.jpg",
            image_file,
            "image/jpeg"
        )
    }

    data = {
        "crop": "Rice"
    }

    response = requests.post(
        url,
        files=files,
        data=data
    )

print("API Status Code:", response.status_code)
print("API Response:")
print(response.text)
