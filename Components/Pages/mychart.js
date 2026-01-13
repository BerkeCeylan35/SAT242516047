window.myChart = {
    createChart: function (canvasId, type, data, options) {
        var ctx = document.getElementById(canvasId).getContext('2d');

        if (typeof Chart !== 'undefined') {
            new Chart(ctx, {
                type: type,
                data: data,
                options: options
            });
        } else {
            console.warn("Chart.js kütüphanesi bulunamadı. Lütfen App.razor dosyasına script tag'ini ekleyin.");
            ctx.font = "16px Arial";
            ctx.fillText("Grafik görüntülenemiyor (Chart.js eksik)", 10, 50);
        }
    }
};
