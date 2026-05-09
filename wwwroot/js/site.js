document.addEventListener("DOMContentLoaded", function () {
    const form = document.getElementById("studentForm");

    if (!form) return;

    form.addEventListener("submit", function (event) {
        const mssv = document.getElementById("MSSV").value.trim();
        const hoTen = document.getElementById("HoTen").value.trim();
        const diemTB = Number(document.getElementById("DiemTB").value);
        const chuyenNganh = document.getElementById("ChuyenNganh").value;

        if (!mssv || !hoTen || !chuyenNganh || Number.isNaN(diemTB) || diemTB < 0 || diemTB > 10) {
            event.preventDefault();
            alert("Vui lòng nhập đầy đủ thông tin. Điểm TB phải nằm trong khoảng 0 đến 10.");
        }
    });
});
