$(document).ready(function () {
    $("#calculateBtn").click(function () {
        let hours = $("#hours").val();
        let rate = $("#rate").val();

        if (hours === "" || hours <= 0) {
            alert("Please enter a positive number of hours.");
            return;
        }

        let total = hours * rate;
        $("#total").val("$" + total);
    });
});
