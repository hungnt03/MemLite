// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
$(document).ready(function () {
    // Tất cả table có id chứa "datatable"
    $('table[id*="datatable"]').each(function () {
        $(this).DataTable({
            "paging": true,
            "searching": true,
            "ordering": true,
            "info": true,
            "lengthChange": true,       // Cho người dùng chọn số bản ghi/trang
            "pageLength": 10,           // Mặc định 10 bản ghi/trang
            "autoWidth": false          // Bỏ auto width để bootstrap responsive tốt hơn
        });
    });

    function speakText(text) {
        if ('speechSynthesis' in window) {
            var utterance = new SpeechSynthesisUtterance(text);
            utterance.lang = 'en-US';
            window.speechSynthesis.speak(utterance);
        }
    }

    $(".reveal-meaning").on("click", function () {
        var $card = $(this).closest(".flashcard");
        $card.find(".word-meaning").toggleClass("d-none");
        var word = $card.find(".word-text").text();
        speakText(word);
    });

    $(".play-audio").on("click", function () {
        var $card = $(this).closest(".flashcard");
        var word = $card.find(".word-text").text();
        speakText(word);
    });

    $(".flashcard").each(function (index) {
        var $card = $(this);
        setTimeout(function () {
            var word = $card.find(".word-text").text();
            speakText(word);
        }, index * 1000);
    });
});
