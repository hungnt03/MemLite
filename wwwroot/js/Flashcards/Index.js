$(document).ready(function () {

    //// Function phát âm từ
    //function speakText(text) {
    //    if ('speechSynthesis' in window) {
    //        var utterance = new SpeechSynthesisUtterance(text);
    //        utterance.lang = 'en-US'; // đổi 'vi-VN' nếu muốn đọc tiếng Việt
    //        window.speechSynthesis.speak(utterance);
    //    } else {
    //        console.warn("Trình duyệt không hỗ trợ TTS");
    //    }
    //}

    //// Reveal nghĩa và đọc từ
    //$(".reveal-meaning").on("click", function () {
    //    var $card = $(this).closest(".flashcard");
    //    var $meaning = $card.find(".word-meaning");
    //    $meaning.toggleClass("d-none");

    //    var word = $card.find(".word-text").text();
    //    speakText(word);
    //});

    //// Tự phát TTS khi flashcard hiển thị lần đầu (tùy chọn)
    //$(".flashcard").each(function (index) {
    //    var $card = $(this);
    //    setTimeout(function () {
    //        var word = $card.find(".word-text").text();
    //        speakText(word);
    //    }, index * 1000); // delay 1s giữa các từ
    //});

    //// Play audio khi bấm nút
    //$(".play-audio").on("click", function () {
    //    var $card = $(this).closest(".flashcard");
    //    var word = $card.find(".word-text").text();
    //    speakText(word);
    //});
});