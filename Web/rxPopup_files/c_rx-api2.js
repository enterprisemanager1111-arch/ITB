
//var wsPath = "../vdAPI567/";
var wsPath = "http://www.heartlandvetsupply.com/vdAPI567/";
var htmlOnFile = "";

function rxAPIDeviceWidth() {
    if (typeof window.innerWidth != 'undefined') {
        return window.innerWidth;
    } else if (typeof document.documentElement != 'undefined'
   && typeof document.documentElement.clientWidth !=
   'undefined' && document.documentElement.clientWidth != 0) {
        return document.documentElement.clientWidth;
    } else {
        return viewportwidth = document.getElementsByTagName('body')[0].clientWidth;
    }
}

function rxAPIDeviceHeight() {
    if (typeof window.innerHeight != 'undefined') {
        return window.innerHeight;
    } else if (typeof document.documentElement != 'undefined'
   && typeof document.documentElement.clientHeight !=
   'undefined' && document.documentElement.clientHeight != 0) {
        return document.documentElement.clientHeight;
    } else {
        return viewportheight = document.getElementsByTagName('body')[0].clientHeight;
    }
}

function validateRxFields() {

    return true;

    var isPetMissing = false;
    var isVetMissing = false;
    var isPetRepeated = false;

    var i = 0;
    $('.cssPet').each(function () {
        $(this).removeClass("objError");
        if ($(this).val() == "0") {
            isPetMissing = true;
            $(this).addClass("objError");
        }
        else {
            var vLineID = $(this).attr("id").replace("petcode_", "");
            var vItemCode = $("#hdnItemCode_" + vLineID).val();
            var vPetCode = $(this).val();
            $('.cssItemCode').each(function () {
                var vCompareLineID = $(this).attr("id").replace("hdnItemCode_", "");
                var vCompareItemCode = $(this).val();
                var vComparePetCode = $("#petcode_" + vCompareLineID).val();
                if (vCompareItemCode == vItemCode &&
                    vComparePetCode == vPetCode &&
                    vCompareLineID != vLineID) {
                    isPetRepeated = true;
                    //$('.cssPet').removeClass("objError")
                    $("#petcode_" + vLineID).addClass("objError");
                }
            });
        }
        i++;
    });

    i = 0;
    $('.cssVet').each(function () {
        $(this).removeClass("objError");
        if ($(this).val() == "0") {
            var vLineID = $(this).attr("id").replace("vetcode_", "");
            if ($("#divVetInfo_" + vLineID).css('display') != 'none') {
                isVetMissing = true;
                $(this).addClass("objError");
            }
        }
        i++;
    });

    if (isPetMissing && isVetMissing) {
        alert('Please, Pet and Vet are required!');
        return false;
    }
    else if (isPetMissing) {
        alert('Please, select a Pet!');
        return false;
    }
    else if (isPetRepeated) {
        alert('Please select a different pet, you already selected this pet for the same medicine above!!');
        return false;
    }
    else if (isVetMissing) {
        alert('Please, select a Vet!');
        return false;
    }
    else if (!document.getElementById('chkVippsAgreement').checked) {
        alert('Please check "Vet-VIPPS terms and conditions" checkbox!');
        return false;
    }
    else {
        //return false;
        return true;
    }
}

function editPet(scid) {
    scid = scid.replace("_", "");
    return GB_showCenter('Edit Pet', '../editPet.html?scid=' + scid +
        '&PetID=' + $('#petcode_' + scid).val(), 600, 500);
}

function addPet(scid) {
    scid = scid.replace("_", "");
    return GB_showCenter('Add a Pet', '../editPet.html?scid=' + scid, 600, 500);
}

function editVet(scid) {
    scid = scid.replace("_", "");
    return GB_showCenter('Edit Vet', '../editVet.aspx?scid=' + scid +
        '&VetID=' + $('#vetcode_' + scid).val(), 600, 500);
}

function addVet(scid) {
    scid = scid.replace("_", "");
    return GB_showCenter('Add a Vet', '../editVet.aspx?scid=' + scid, 600, 500);
}

function savePartnerPet(PetID, CounterID) {
    if (PetID == "0" || PetID == "")
        $('#btAddEditPet_' + CounterID).hide();
    else
        $('#btAddEditPet_' + CounterID).show();
    var vToken = $('#hdnToken').val();
    var paramsRxOnFile = { Counter: CounterID, PetCode: PetID, Token: vToken };

    $.ajax({
        type: "POST",
        url: "ActionService.asmx/Allivet_PartnerRxOnFileHTML",
        data: JSON.stringify(paramsRxOnFile),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
        success: function (result) {
            $("#divRxCardContainer_" + CounterID).html(result.d);
            if (result.d != "") {
                $("#divRxDelivery_" + CounterID).hide();
                $("#divVetInfo_" + CounterID).hide();
                $("#divAddress_" + CounterID).hide();
            }
            else {
                $('#rxdelivery_' + CounterID + ' option:eq(0)').prop('selected', true);
                $("#divVetInfo_" + CounterID).show();
                $("#divRxDelivery_" + CounterID).show();
                $("#divAddress_" + CounterID).hide();
            }
        },
        fail: function (result) {
        }
    });


    $("#petcode_" + CounterID).removeClass("objError");
    var params = { PetCode: PetID, Counter: CounterID, Token: vToken };
    callWebService(params, "Allivet_SavePartnerPet");
    //alert('termino');
}

function savePartnerVet(VetID, CounterID) {
    $("#vetcode_" + CounterID).removeClass("objError");
    var params = { VetCode: VetID, Counter: CounterID, Token: $('#hdnToken').val() };
    callWebService(params, "Allivet_SavePartnerVet");
}

function removeLine(CounterID) {
    var params = { Counter: CounterID, Token: $('#hdnToken').val() };
    if (confirm('Are you sure you want to delete this item?')) {
        callWebService(params, "Allivet_DeletePartnerOrderLine");
        $("#rxinforow_" + CounterID).remove();
    }
}

function callWebService(params, webServceName) {
    $.ajax({
        type: "POST",
        url: "ActionService.asmx/" + webServceName,
        data: JSON.stringify(params),
        dataType: "json",
        async: false,
        contentType: "application/json; charset=utf-8",
        success: function (result) {
            htmlOnFile = result.id;
        },
        error: function (message, textStatus, exception) { return ""; },
        fail: function (result) {
            alert("Was not posible to save the selected option");
            return;
        }
    });
}


function callWebServiceHL(params, webServceName) {
    var r;
    $.ajax({
        type: "POST",
        url: "../" + wsPath + "vdWS.asmx/" + webServceName,
        data: JSON.stringify(params),
        
        async: false,

        //dataType: "json",
        //contentType: "application/xml; charset=utf-8",        

        dataType: "xml",
        contentType: "application/json; charset=utf-8",

        success: function (result) {
            result=$(result).find("message").html();
            r = ({ msg: "success", result: result });
        },
        error: function (message, textStatus, exception) {
            r = ({ msg: "error", message: message, textStatus: textStatus, exception: exception });
        },
        fail: function (result) {
            //alert("Was not posible to save the selected option");
            r= ({ msg: "fail", result: result });
        }
    });
    return r;
}



// get querystring parameters
function getParameterByName(name) {
    name = name.replace(/[\[]/, "\\[").replace(/[\]]/, "\\]");
    var regex = new RegExp("[\\?&]" + name + "=([^&#]*)"),
        results = regex.exec(location.search);
    return results === null ? "" : decodeURIComponent(results[1].replace(/\+/g, " "));
}

function dateTo_mm_dd_yyyy(strDOB_yyyy_mm_dd)
{
    var strDOB = "";

    if (strDOB_yyyy_mm_dd != null) {
        strDOB_yyyy_mm_dd = strDOB_yyyy_mm_dd.substr(0, 10);
        strDOB = strDOB_yyyy_mm_dd.substr(5, 2) + "-" + strDOB_yyyy_mm_dd.substr(8, 2) + "-" + strDOB_yyyy_mm_dd.substr(0, 4);
    }

    return strDOB;
}

function dateTo_yyyy_mm_dd(strDOB_mm_dd_yyyy) {
    var strDOB = "";

    if (strDOB_mm_dd_yyyy != null) {
        strDOB_mm_dd_yyyy = strDOB_mm_dd_yyyy.substr(0, 10);
        strDOB = strDOB_mm_dd_yyyy.substr(6, 4) + "-" + strDOB_mm_dd_yyyy.substr(0, 2) + "-" + strDOB_mm_dd_yyyy.substr(3, 2);
    }

    return strDOB;
}