document.addEventListener("DOMContentLoaded", function () {
    if (userRole == "User") {
        //$(".Edit").hide();
        //$(".delete").hide();
        $(".Save").hide();
        $(".action").hide();
        $(".userHIDE").hide();
    } else if (userRole == "SuperAdmin") {
        //$(".Save").hide();
        //$(".Edit").hide();
        $(".delete").hide();
    }
    else {
        
        $(".Edit").show();
        $(".delete").show();
        $(".Save").show();
    }
});