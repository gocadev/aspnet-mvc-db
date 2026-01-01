//$(function () {
//    $('.datepicker').datepicker({
//        dateFormat: "dd.mm.yy",
//        changeYear: true,
//        showOn: "button"
//    }).css("display","inline-block")
//        .next("button").button({
//            icons:{ primary: "ui-icon-calendar" },
//            label: "Izaberi datum",
//            text: false
//        });
//});
//$('#datepicker').datepicker({
//    format: "dd/mm/yyyy",
//    language:"rs"   
//});

function changeKolSkart(i) {
    var url = "/Recepture/GetItemsValues";
    $.post(url, {
        kolicina: $('#idkolicina'+i).val(),
        skart: $('#idskart'+i).val()
    },
        function (model) {
            $('#idiznosskarta'+i).val(model.iznosSkarta);
            $('#idnomkolicina'+i).val(model.nominalnaKolicina);
        });
}


function changeFJM(i) {
        var url = "/Recepture/GetItems";
        $.post(url, {
            idZalihe: $('#idmaterijal' + i).val()
        },
            function (model) {
                $('#idfaktor' + i).val(model.faktor);
                $('#idjedmere' + i).val(model.jedMere);
            });
}

//$('#idzalihe', '#idobjekat').change(function () {
function changeDokumentStavke(i) {
    var url = "/DokumentStavke/GetItemsCena";
    $.post(url, {
        idZalihe: $('#idzalihe' + i ).val(),
        idObjekat: $('#idobjekat').val()
    },
        function (model) {
            $('#idfaktor' + i ).val(model.faktor);
            $('#idjedmere' + i ).val(model.jedMere);
            $('#idcena' + i ).val(model.cena);
            $('#idtip' + i ).val(model.tip);
            $('#idvrednost' + i ).val(model.vrednost);
        });
}

//$('#idkolicina' + i.toString(), '#idcena' + i.toString(), '#idfaktor' + i.toString()).change(function () {
function izracunajVrednost(i) {
    var url = "/DokumentStavke/GetVrednost";
    $.post(url, {
        cena: $('#idcena' + i).val(),
        faktor: $('#idfaktor' + i).val(),
        kolicina: $('#idkolicina' + i).val()
    },
        function (model) {
            $('#idvrednost' + i).val(model.vrednost);
        });
};


$('#objzaliheid').change(function () {
    var url = "/ObjekatZalihe/GetObjekatZaliheItem";
    $.post(url, {
        idZalihe: $('#objzaliheid').val(),
    },
        function (model) {
            $('#objfaktor').val(model.faktor);
            $('#objtip').val(model.tip);
            $('#objjm').val(model.jedMere);
        });
});

//$('#idreceptura').change(function () {
function dodajStavkeRecepture() {
    var url = "/ProizvodniNalog/GetItemsReceptura";
    $.post(url, {
        idReceptura: $('#idreceptura').val(),
        idObjekatMaterijal: $('#idobjekatmaterijal').val(),
        kolicinaProizvoda: $('#idkolproizvod').val()
    }, 
        function (model) {
            $.each(model, function (i) {
              
                $('#idstavka' + i).val(model[i].stavka);
                $('#idzalihe' + i).val(model[i].materijalId);
                $('#idkolicina' + i).val(model[i].kolicina);
                $('#idcena' + i).val(model[i].cena);
                $('#idskart' + i).val(model[i].skart);
                $('#idjedmere' + i).val(model[i].jedMere);
                $('#idvrednost' + i).val(model[i].vrednost);
            });
        })
};

//dozvola za kreiranje dokumenta
$('#idchk').change(function () {
    var url = "/ProizvodniNalog/SetCreateDoc";
    $.post(url, {
        idpn: $('#idpn').val(),
        idchk: $('#idchk').val(),
    },
        function (model) {
            $('#idchk').val(model.createDoc);
        });
});

//dozvola za praćenje bilansa utrošenog materijala
$('#idtip').change(function () {
    var url = "/ProizvodniNalog/SetTipBilansa";
    $.post(url, {
        idtip: $('#idtip').val(),
    },
        function (model) {
            $('#idtip').val(model.tipIzvestaja);
        });
});

$('#idproizvod').change(function () {
    var url = "/ProizvodniNalog/GetNalogProizvod";
    $.post(url, {
        idProizvod: $('#idproizvod').val(),
    },
        function (model) {
            $('#idfakproizvod').val(model.faktor);
            $('#idjmproizvod').val(model.jedMere);

        });
});

function getUkupniTrosak() {
    var url = "/ProizvodniNalog/GetUkupniTrosak";
    $.post(url, {
        kolicina: $('#idkolproizvod').val(),
        cena: $('#idcenaproizvod').val()
    },
        function (model) {
            $('#idvredproizvod').val(model.vrednost);
        });
};

function getItemNalog(i) {
    var url = "/ProizvodniNalog/GetItemNalog";
    $.post(url, {
        idMaterijal: $('#idzalihe' + i).val(),
        idObjekatMaterijal: $('#idobjekatmaterijal').val()
    },
        function (model) {
            $('#idjedmere' + i).val(model.jedMere);
            $('#idvrednost' + i).val(model.vrednost);
        });
};

function vrednostStavkiNaloga(i) {
    var url = "/ProizvodniNalog/GetItemsValues";
    $.post(url, {
        kolicina: $('#idkolicina' + i).val(),
        skart: $('#idskart' + i).val(),
        cena: $('#idcena' + i).val()
    },
        function (model) {
            $('#idvrednost'+ i).val(model.vrednost);
        });
};

function changeDate() {
    var url = "/ProizvodniNalog/GetIzvestajDatum";
    $.post(url, {
        odDatuma: $('#idoddatuma').val(),
        doDatuma: $('#iddodatuma').val(),
    },
        function (model) {
            $('#idoddatuma').val(model.odDatuma);
            $('#iddodatuma').val(model.doDatuma);
        });
};




//function printResult() {
//    var DocumentContainer = document.getElementsByClassName("page")[0];
//    var WindowObject = window.open("", "Štampa", "width=750,height=650,top=50,left=50,toolbars=no,scrollbars=yes,status=no,resizable=yes");
//    //WindowObject.document.open("css/print.css");
//    WindowObject.document.write(DocumentContainer.innerHTML);


//    WindowObject.document.close();
//    WindowObject.focus();
//    WindowObject.print();
//    WindowObject.close();
//}

function printResult() {
    //var DocumentContainer = document.getElementsByClassName("page")[0];
    window.print();

}


//var name = "GradnjaProCookie";
//window.addEventListener('unload', function (event) {
//    document.cookie = this.name + '=; expires=Thu, 01 Jan 1970 00:00:01 GMT;';
//});