// wwwroot/js/imageUpload.js

document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById('uploadForm');
    if (form) {
        form.onsubmit = async (e) => {
            e.preventDefault();
            const formData = new FormData(form);
            try {
                const productId = form.dataset.productId; // ProductId'yi formun data attribute'undan al
                const response = await fetch(`/api/ProductImages/${productId}`, {
                    method: 'POST',
                    body: formData,
                });
                const result = await response.json();
                console.log("Image uploaded successfully:", result);
            } catch (error) {
                console.error("Error uploading image:", error);
            }
        };
    }
});
