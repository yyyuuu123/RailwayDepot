// Автоматическое обновление данных каждые 30 секунд
function startAutoRefresh() {
    setInterval(() => {
        $('.track-card').each(function () {
            const trackNumber = $(this).find('.track-header h3').text().replace('Тупик ', '');
            refreshTrackData(trackNumber);
        });
    }, 30000);
}

// Обновление данных для конкретного тупика
function refreshTrackData(trackNumber) {
    $.get(`/Depot/GetTrackData?trackNumber=${trackNumber}`, function (data) {
        $(`#track-${trackNumber}-wagons`).html(data);
    });
}

// Инициализация при загрузке страницы
$(document).ready(function () {
    // Инициализация тултипов
    $('[data-toggle="tooltip"]').tooltip();

    // Запуск автообновления
    startAutoRefresh();

    // Обработка клика по вагону
    $(document).on('click', '.wagon-card', function () {
        $('.wagon-card').removeClass('selected');
        $(this).addClass('selected');
    });
});

// Форматирование времени для отображения
function formatWagonTime(dateTime) {
    if (!dateTime) return '--:--';
    const date = new Date(dateTime);
    return date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
}