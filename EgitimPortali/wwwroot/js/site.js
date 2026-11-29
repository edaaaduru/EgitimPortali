// EğitimPortalı - ortak JavaScript fonksiyonları

// Sayfadaki Anti-Forgery token değerini döndürür (AJAX POST isteklerinde gönderilir)
function getToken() {
    return $('input[name="__RequestVerificationToken"]').first().val();
}

// Basit bildirim kutusu (sayfa yenilenmeden gösterilir)
function showToast(message, type) {
    type = type || 'success';
    var id = 'toast' + Date.now();
    var html =
        '<div id="' + id + '" class="toast align-items-center text-white bg-' + type + ' border-0" role="alert" aria-live="assertive" aria-atomic="true">' +
        '<div class="d-flex"><div class="toast-body">' + message + '</div>' +
        '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Kapat"></button></div></div>';

    var container = $('#toastContainer');
    if (container.length === 0) {
        $('body').append('<div id="toastContainer" class="toast-container position-fixed bottom-0 end-0 p-3" style="z-index:1100"></div>');
        container = $('#toastContainer');
    }
    container.append(html);
    var toast = new bootstrap.Toast(document.getElementById(id), { delay: 4000 });
    toast.show();
}
