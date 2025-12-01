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
});
