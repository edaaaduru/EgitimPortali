// ===== Yönetim Paneli - SignalR Bağlantısı =====
// Sunucudaki AdminHub'a (/admin-hub) bağlanır ve gelen anlık bildirimleri gösterir.
// Sunucu tarafında Controller'lar IHubContext<AdminHub> ile mesaj gönderir.

var adminHub = new signalR.HubConnectionBuilder()
    .withUrl("/admin-hub")
    .withAutomaticReconnect()                     // Bağlantı koparsa otomatik yeniden bağlan
    .configureLogging(signalR.LogLevel.Information)
    .build();

var unreadNotifications = 0;

function escapeHtml(text) {
    return $("<div>").text(text).html();
}

function setHubStatus(text, css) {
    $("#hubStatus").removeClass().addClass("badge badge-" + css).text(text);
}

// Sağ üstte kısa süreli bildirim kutusu
function showAdminToast(n) {
    var container = $("#hubToastContainer");
    if (container.length === 0) {
        $("body").append('<div id="hubToastContainer" style="position:fixed;top:80px;right:20px;z-index:1080;width:340px;"></div>');
        container = $("#hubToastContainer");
    }
    var toast = $(
        '<div class="toast shadow" role="alert" aria-live="assertive" aria-atomic="true" data-delay="6000">' +
        '<div class="toast-header">' +
        '<i class="fas ' + n.icon + ' text-' + n.color + ' mr-2"></i>' +
        '<strong class="mr-auto">Canlı Bildirim</strong><small class="text-muted">' + n.time + '</small>' +
        '<button type="button" class="ml-2 mb-1 close" data-dismiss="toast" aria-label="Kapat"><span aria-hidden="true">&times;</span></button>' +
        '</div>' +
        '<div class="toast-body">' + escapeHtml(n.message) + '</div></div>');
    container.prepend(toast);
    toast.toast("show");
    toast.on("hidden.bs.toast", function () { toast.remove(); });
}

// 1) Yeni bildirim geldiğinde
adminHub.on("onNotification", function (n) {
    // Üst menüdeki zil simgesi
    unreadNotifications++;
    $("#notifyCount").text(unreadNotifications).show();
    $("#notifyEmpty").remove();
    $("#notifyList").prepend(
        '<a class="dropdown-item d-flex align-items-center" href="#">' +
        '<div class="mr-3"><div class="icon-circle bg-' + n.color + '"><i class="fas ' + n.icon + ' text-white"></i></div></div>' +
        '<div><div class="small text-gray-500">' + n.time + '</div><span>' + escapeHtml(n.message) + '</span></div></a>');
    $("#notifyList > a").slice(8).remove();

    // Dashboard'daki "Canlı Akış" listesi (sadece Dashboard'da var)
    if ($("#liveFeed").length) {
        $("#liveFeedEmpty").remove();
        $("#liveFeed").prepend(
            '<li class="list-group-item d-flex align-items-start live-new">' +
            '<i class="fas ' + n.icon + ' text-' + n.color + ' mt-1 mr-3"></i>' +
            '<div class="flex-grow-1">' + escapeHtml(n.message) + '</div>' +
            '<small class="text-muted ml-2">' + n.time + '</small></li>');
        $("#liveFeed > li").slice(10).remove();
    }

    showAdminToast(n);
});

// 2) Bir sayaç değiştiğinde (ör. üye sayısı) data-live="..." olan alanları güncelle
adminHub.on("onCountUpdate", function (key, value) {
    $('[data-live="' + key + '"]').each(function () {
        var el = $(this);
        el.text(value).addClass("live-flash");
        setTimeout(function () { el.removeClass("live-flash"); }, 1500);
    });
});

// 3) Panelde çevrimiçi kişi sayısı
adminHub.on("onOnlineCount", function (count) {
    $('[data-live="onlineCount"]').text(count);
});

// Zile tıklanınca okunmamış sayısını sıfırla
$(document).on("click", "#alertsDropdown", function () {
    unreadNotifications = 0;
    $("#notifyCount").hide();
});

// Bağlantı durumları
adminHub.onreconnecting(function () { setHubStatus("Yeniden bağlanıyor...", "warning"); });
adminHub.onreconnected(function () { setHubStatus("● Canlı", "success"); });
adminHub.onclose(function () { setHubStatus("Bağlantı yok", "danger"); });

// Bağlantıyı başlat
adminHub.start()
    .then(function () {
        setHubStatus("● Canlı", "success");
        console.log("SignalR bağlantısı başarılı.");
    })
    .catch(function (err) {
        setHubStatus("Bağlantı yok", "danger");
        console.error("SignalR bağlantı hatası: " + err);
    });
