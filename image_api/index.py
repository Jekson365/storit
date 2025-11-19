from flask import Flask, request, jsonify
from PIL import Image
import os
from io import BytesIO

app = Flask(__name__)

@app.route('/upload', methods=['POST'])
def upload_image():
    if 'image' not in request.files:
        return jsonify({"error": "No image part in the request"}), 400
    file = request.files['image']
    folderId = request.form.get('folder_id')
    file_name = request.form.get("file_name")
    
    upload_dir = "../api/wwwroot/uploads/" + folderId + "/low"
    if file.filename == '':
        return jsonify({"error": "No selected file"}), 400

    try:
        img = Image.open(file.stream)
    except Exception:
        return jsonify({"error": "Invalid image file"}), 400

    reduced_filename = f"{file_name}"
    save_path = os.path.join(upload_dir, reduced_filename)

    img = img.convert("RGB")  # JPEG compatible
    img.save(save_path, "JPEG", quality=10)

    return jsonify({"message": "Image uploaded and reduced quality saved", "filename": reduced_filename})

if __name__ == '__main__':
    app.run(debug=True)
