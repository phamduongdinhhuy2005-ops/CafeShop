document.addEventListener('DOMContentLoaded', function () {

    // Auto hide toasts after 4 seconds
    document.querySelectorAll('.toast.show').forEach(function (toast) {
        setTimeout(function () {
            new bootstrap.Toast(toast).hide();
        }, 4000);
    });

    // Image preview khi chọn file upload
    document.querySelectorAll('input[type="file"]').forEach(input => {
        input.addEventListener('change', function (event) {
            const file = event.target.files[0];
            if (file) {
                const reader = new FileReader();
                reader.onload = function (e) {
                    const preview = document.getElementById('previewImage');
                    if (preview) {
                        preview.src = e.target.result;
                        preview.style.display = 'block';
                    }
                    const wrapper = document.getElementById('imagePreviewWrapper');
                    if (wrapper) wrapper.style.display = 'block';
                };
                reader.readAsDataURL(file);
            }
        });
    });

    // Smooth scroll cho anchor links
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                e.preventDefault();
                target.scrollIntoView({ behavior: 'smooth', block: 'start' });
            }
        });
    });

});
