<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EditPet.aspx.cs" Inherits="vdAPI567_EditPet" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <title>Create a New Pet</title>
    <link href="./rxPopup_files/lightbox.css" type="text/css" rel="Stylesheet" />
    <link href="./rxPopup_files/lightbox2.css" type="text/css" rel="Stylesheet" />
    
    <script type="text/javascript" src="./rxPopup_files/jquery.min.v1.7.2.js"></script>
    <script type="text/javascript" src="./rxPopup_files/placeholders.min.js"></script>
    <script type="text/javascript" src="./rxPopup_files/c_rx-api.js"></script>
    <style type="text/css">
     #lblMsgError{margin:0 0 10px;padding:5px}
    .topBorder{border-top:2px solid #e4e4e4;}
    #Label1{line-height:15px!important}
    #lblTakingMedications,#lblMedicalConditions,#lblMedicationAllergies,#lbltOtherAllergies{font-weight:700}
    .tar{text-align:right}
    .w74{width:74px;display:inline-block}
    .w80{width:80px;display:inline-block}
    .w100{width:98px;display:inline-block}
    .cb{clear:both}
    .w98p{width:98%;height:40px}
    .w25p{width:25%}
    .w50p{width:315px;margin-bottom:2px;}
    .w60p{width:60%}
    .w40p{width:40%}
    .w90p{width:90%}
    .fr{float:right}
    .fs12{font-size:12px;font-weight:400}
    .mr5p{margin-right:5%}
    #divMedicalConditions{overflow:auto;height:140px}
    #chkMedicalConditions{width:100%}
    #chkMedicalConditions td{line-height:17px;padding:0!important;vertical-align:top}
    input[type="text"],SELECT{padding:4px!important}
    #tblbContent{margin-left:4px}
    #tblbContent > tbody > tr > td{padding:1px 0 1px 2px !important}
    #tblbContent{line-height:20px!important}
    #tblbContent SPAN{line-height:13px;padding:0 0 3px}
    .checkBoxCss label{padding-right:5px}
    #rbtnGender{float:left}
    #rbtnGender td{padding:0!important}
    #rbtnGender label{padding:0!important;font-size:12px}
    #rbtnGender input{margin-left:0!important}
    #tblIsPregnant{margin-left:10px}
    #chkIsPregnant{margin-top:5px}
    #lblIsPregnantCaption{margin-top:4px}
    #txtOtherPetType{width:203px}
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#rbtnGender input').on('change', function () {
                showIsPregnant($('input[name="rbtnGender"]:checked', '#rbtnGender').val());
            });
            showIsPregnant($('input[name="rbtnGender"]:checked', '#rbtnGender').val());
            $('#txtTakingMedications').attr("maxlength", "400");
            $('#txtMedicalConditions').attr("maxlength", "400");
            $('#txtMedicationAllergies').attr("maxlength", "400");
            $('#txtOtherAllergies').attr("maxlength", "400");

            selectPetType();
        });

        function showIsPregnant(vGender) {
            //$('#chkIsPregnant').removeAttr("checked");
            if (vGender == 'f')
                $('#tblIsPregnant').show();
            else
                $('#tblIsPregnant').hide();
        }

        function selectMedicalConditions() {
            var vhdnMedicalConditions = document.getElementById('hdnMedicalConditions');
            vhdnMedicalConditions.value = "";
            var TargetBaseControl = document.getElementById('chkMedicalConditions');
            var Inputs = TargetBaseControl.getElementsByTagName('input');
            for (var n = 0; n < Inputs.length; ++n)
                if (Inputs[n].checked)
                    vhdnMedicalConditions.value = vhdnMedicalConditions.value + Inputs[n].value + ";";
        }

        //does not use hidden fields pages that run out of the template
        function selectPetType() {
            var vtxtOtherPetType = document.getElementById('txtOtherPetType');
            vtxtOtherPetType.style.display = "none";

            var vlstBreed = document.getElementById('lstBreed');
            var vlstPetType = document.getElementById('lstPetType');
            var vlblBreed = document.getElementById('lblBreed');
            var vtxtBreed = document.getElementById('txtBreed');
            vlblBreed.innerHTML = "Breed:";

            if (vlstPetType.value == 'Cat') {
                vlstBreed.style.display = '';
                vlblBreed.style.display = '';
                var vlstCatsBreed = document.getElementById('lstCatsBreed');
                vlstBreed.options.length = 0;
                for (var i = 0; i < vlstCatsBreed.length; i++) {
                    vlstBreed.options[i] = new Option(vlstCatsBreed[i].value, vlstCatsBreed[i].value, true, false);
                    if (vlstCatsBreed[i].value == vtxtBreed.value)
                        vlstBreed.options[i].selected = 'selected';
                }
            }
            else if (vlstPetType.value == 'Dog') {
                vlstBreed.style.display = '';
                vlblBreed.style.display = '';
                var vlstDogsBreed = document.getElementById('lstDogsBreed');
                vlstBreed.options.length = 0;
                for (var i = 0; i < vlstDogsBreed.length; i++) {
                    vlstBreed.options[i] = new Option(vlstDogsBreed[i].value, vlstDogsBreed[i].value, true, false);
                    if (vlstDogsBreed[i].value == vtxtBreed.value)
                        vlstBreed.options[i].selected = 'selected';
                }

            } else if (vlstPetType.value.toLowerCase() == 'other') {
                vtxtOtherPetType.style.display = "";
                vlstBreed.style.display = 'none';
                vlblBreed.innerHTML = "Species Type:";
                vlblBreed.style.display = '';
                vtxtOtherPetType.focus();
            }
            else {
                vlstBreed.options.length = 1;
                vlstBreed.style.display = 'none';
                vlblBreed.style.display = 'none';
            }
        }

        function selectRxPet(gvRx) {
            var TargetBaseControl = document.getElementById(gvRx);
            var Inputs = TargetBaseControl.getElementsByTagName('input');
            var vhdnRxList = document.getElementById('hdnRxList');
            vhdnRxList.value = '';
            for (var n = 0; n < Inputs.length; ++n) {
                if (Inputs[n].type == 'hidden' && Inputs[n].id.indexOf('hdnItemCode', 0) >= 0) {
                    if (vhdnRxList.value == '')
                        vhdnRxList.value = Inputs[n].value;
                    else
                        vhdnRxList.value = vhdnRxList.value + '^' + Inputs[n].value;
                }

                if ((Inputs[n].type == 'hidden' &&
                    (Inputs[n].id.indexOf('hdnItemCounter', 0) >= 0 ||
                     Inputs[n].id.indexOf('hdnPetCode', 0) >= 0 ||
                     Inputs[n].id.indexOf('hdnVetCode', 0) >= 0)) ||
                    (Inputs[n].type == 'text' && Inputs[n].id.indexOf('txtOrderQty', 0) >= 0))
                    vhdnRxList.value = vhdnRxList.value + ';' + Inputs[n].value;

                if (Inputs[n].type == 'checkbox')
                    vhdnRxList.value = vhdnRxList.value + ';' + Inputs[n].checked;

            };
        }
    </script>
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
</head>
<body>
    <form id="frmMyPets" runat="server" method="post">

        <table style="width: 100%">
            <tr>
                <td align="center" colspan="8">
                    
                </td>
            </tr>
            <tr>
                <td align="center" colspan="8">
                    <table id="tblbContent" cellpadding="0" cellspacing="0" width="100%">
                        <!--
                        <tr>
                            <td colspan="5">
                                <span class="fr"><label for="chkIsDeceased">Deceased</label><input id="chkIsDeceased" type="checkbox" name="chkIsDeceased" /></span>
                            </td>
                        </tr>
                        -->
                        <tr>
                            <td colspan="5">
                                <div class="fl w50p">
                                    <span id="lblPN" class="fl w80">Pet Name<b class='red'>*</b></span>
                                    <input name="txtPetName" type="text" value="" maxlength="100" id="txtPetName" autocomplete="off" name="txtPetName" placeholder="Enter only one pet name" class="fl" />
                                </div>
                                <div class="fl w50p">
                                    <span id="Label1" class="fl w80">Owner's<br/>name<b class='red'>*</b></span>
                                   <table cellspacing="0" cellpadding="0">
                                                        <tr>
                                                            <td>
                                                                <input name="txtPetOwner" type="text" value="" maxlength="60" id="txtPetOwner" autocomplete="off" name="txtPetOwner" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <b class="red fs12">Owner's name on Vet's file</b>
                                                            </td>
                                                        </tr>
                                                    </table>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">
                                <div class="fl w50p">
                                    <span id="lblS" class="fl w80">Type<b class='red'>*</b></span>
                                    <select name="lstPetType" id="lstPetType" class="fl">
	<option value="Pet Type">Pet Type</option>
	<option value="Dog">Dog</option>
	<option value="Cat">Cat</option>
	<option value="Horse">Horse</option>
	<option value="Bird">Bird</option>
	<option value="Camel">Camel</option>
	<option value="Ferret">Ferret</option>
	<option value="Fish">Fish</option>
	<option value="Goat">Goat</option>
	<option value="Pig">Pig</option>
	<option value="Hamster">Hamster</option>
	<option value="Iguana">Iguana</option>
	<option value="Rabbit">Rabbit</option>
	<option value="Rat">Rat</option>
	<option value="Snake">Snake</option>
	<option value="Turtle">Turtle</option>
	<option value="Cattle">Cattle</option>
	<option value="Chicken">Chicken</option>
	<option value="Guinea Pig">Guinea Pig</option>
	<option value="Llama">Llama</option>
	<option value="Primate">Primate</option>
	<option value="Reptiles">Reptiles</option>
	<option value="Rodent">Rodent</option>
	<option value="Ruminant">Ruminant</option>
	<option value="Sheep">Sheep</option>
	<option value="Swine">Swine</option>
	<option value="Turkey">Turkey</option>
	<option value="Other">Other</option>
</select>
                                </div>
                                <div class="fl w50p">
                                    <span id="lblBreed" class="fl w80">Breed</span>
                                    <select name="lstBreed" id="lstBreed" class="fl" >
	
                                    </select>
                                    <input name="txtOtherPetType" type="text" maxlength="30" id="txtOtherPetType" />
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">
                                <div class="fl w50p">
                                    <span id="Label3" class="fl w80">Gender</span>
                                    <table id="rbtnGender" class="fl" style="padding: 0px;">
	<tr>
		<td><input id="rbtnGender_0" type="radio" name="rbtnGender" value="f" /><label for="rbtnGender_0">Female</label></td><td><input id="rbtnGender_1" type="radio" name="rbtnGender" value="m" /><label for="rbtnGender_1">Male</label></td>
	</tr>
</table>

                                    <table id="tblIsPregnant" class="fl" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td>
                                                <span id="lblIsPregnantCaption" class="fl">Is Pregnant</span>
                                                <span class="fl"><input id="chkIsPregnant" type="checkbox" name="chkIsPregnant" /></span>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <div class="fl w50p">
                                    <span id="Label5" class="fl w80">Weight</span>

                                    <table class="fl w25p" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td align="left">
                                                <input name="txtWeight" type="text" value="" maxlength="30" id="txtWeight" autocomplete="off" name="txtWeight" style="width:60px;" />

                                            </td>
                                            <td align="right">
                                                <span id="Label6">lbs</span>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">
                                <div class="fl w50p">
                                    <span id="Label14" class="fl w80">Birthday<b class='red'>*</b></span>
                                    <!--<input name="txtDateOfBirth" type="text" value="" maxlength="10"  id="txtDateOfBirth" placeholder="mm-dd-yyyy" class="fl" autocomplete="off" />-->
                                    <select name="lstPetDOBMonth" id="lstPetDOBMonth" class="fl">
                                        <option value=""></option>
                                        <option value="0">Jan</option>
                                        <option value="1">Feb</option>
                                        <option value="2">Mar</option>
                                        <option value="3">Apr</option>
                                        <option value="4">May</option>
                                        <option value="5">June</option>
                                        <option value="6">July</option>
                                        <option value="7">Aug</option>
                                        <option value="8">Sept</option>
                                        <option value="9">Oct</option>
                                        <option value="10">Nov</option>
                                        <option value="11">Dev</option>
                                    </select>&nbsp;
                                    <select name="lstPetDOBDay" id="lstPetDOBDay" class="fl">
                                        <option value=""></option>
                                        <option value="1">1</option>
                                        <option value="2">2</option>
                                        <option value="3">3</option>
                                        <option value="4">4</option>
                                        <option value="5">5</option>
                                        <option value="6">6</option>
                                        <option value="7">7</option>
                                        <option value="8">8</option>
                                        <option value="9">9</option>
                                        <option value="10">10</option>
                                        <option value="11">11</option>
                                        <option value="12">12</option>
                                        <option value="13">13</option>
                                        <option value="14">14</option>
                                        <option value="15">15</option>
                                        <option value="16">16</option>
                                        <option value="17">17</option>
                                        <option value="18">18</option>
                                        <option value="19">19</option>
                                        <option value="20">20</option>
                                        <option value="21">21</option>
                                        <option value="22">22</option>
                                        <option value="23">23</option>
                                        <option value="24">24</option>
                                        <option value="25">25</option>
                                        <option value="26">26</option>
                                        <option value="27">27</option>
                                        <option value="28">28</option>
                                        <option value="29">29</option>
                                        <option value="30">30</option>
                                        <option value="31">31</option>
                                    </select>&nbsp;
                                    <select name="lstPetDOBYear" id="lstPetDOBYear" class="fl">
                                        <option value=""></option>
                                        <option value="2018">2018</option>
                                        <option value="2017">2017</option>
                                        <option value="2016">2016</option>
                                        <option value="2015">2015</option>
                                        <option value="2014">2014</option>
                                        <option value="2013">2013</option>
                                        <option value="2012">2012</option>
                                        <option value="2011">2011</option>
                                        <option value="2010">2010</option>
                                        <option value="2009">2009</option>
                                        <option value="2008">2008</option>
                                        <option value="2007">2007</option>
                                        <option value="2006">2006</option>
                                        <option value="2005">2005</option>
                                        <option value="2004">2004</option>
                                        <option value="2003">2003</option>
                                        <option value="2002">2002</option>
                                        <option value="2001">2001</option>
                                        <option value="2000">2000</option>
                                        <option value="1999">1999</option>
                                        <option value="1998">1998</option>
                                        <option value="1997">1997</option>
                                        <option value="1996">1996</option>
                                        <option value="1995">1995</option>
                                        <option value="1994">1994</option>
                                        <option value="1993">1993</option>
                                        <option value="1992">1992</option>
                                        <option value="1991">1991</option>
                                        <option value="1990">1990</option>
                                        <option value="1989">1989</option>
                                        <option value="1988">1988</option>
                                        <option value="1987">1987</option>
                                        <option value="1986">1986</option>
                                        <option value="1985">1985</option>
                                        <option value="1984">1984</option>
                                        <option value="1983">1983</option>
                                        <option value="1982">1982</option>
                                        <option value="1981">1981</option>
                                        <option value="1980">1980</option>
                                    </select>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">&nbsp;</td>
                        </tr>
                        <tr>
                            <td colspan="5" class="topBorder">&nbsp;</td>
                        </tr>
                        <tr>
                            <td colspan="5">

                                <span id="lblTakingMedications" class="fl">List all medications your pet is taken if any</span>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" colspan="5">
                                <textarea name="txtTakingMedications" rows="2" cols="20" id="txtTakingMedications" class="fl w98p" placeholder="">
</textarea>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">
                                <span id="lblMedicalConditions" class="fl">List all medical conditions if any</span>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" colspan="5">
                                <textarea name="txtMedicalConditions" rows="2" cols="20" id="txtMedicalConditions" class="fl w98p" placeholder="">
</textarea>

                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">
                                <span id="lblMedicationAllergies" class="fl">List all medications which your pet is allergic to if any</span>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" colspan="5">

                                <textarea name="txtMedicationAllergies" rows="2" cols="20" id="txtMedicationAllergies" class="fl w98p" placeholder="">
</textarea>

                            </td>
                        </tr>
                        <tr style="display:none">
                            <td colspan="5">
                                <span id="lbltOtherAllergies" class="fl">Other Allergies</span>
                            </td>
                        </tr>
                        <tr style="display:none">
                            <td align="left" colspan="5">
                                <textarea name="txtOtherAllergies" rows="2" cols="20" id="txtOtherAllergies" class="fl w98p" placeholder="">
</textarea>

                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="8">
                    <input type="submit" name="btnSave" value="Save" id="btnSave" class="btnClass mrt8" />
                    <input  type="submit" name="btnCancel" value="Cancel" id="btnCancel" class="btnClass mrt8" /></td>
            </tr>
        </table>
        <select name="lstDogsBreed" id="lstDogsBreed" style="display: none">
	<option value="Affenpinscher Dog">Affenpinscher Dog</option>
	<option value="Afghan Hound Dog">Afghan Hound Dog</option>
	<option value="Airedale Terrier Dog">Airedale Terrier Dog</option>
	<option value="Akbash Dog">Akbash Dog</option>
	<option value="Akita Dog">Akita Dog</option>
	<option value="Alaskan Klee Kai Dog">Alaskan Klee Kai Dog</option>
	<option value="American Eskimo Dog">American Eskimo Dog</option>
	<option value="American Foxhound Dog">American Foxhound Dog</option>
	<option value="American Staffordshire Terrier">American Staffordshire Terrier</option>
	<option value="American Water Spaniel Dog">American Water Spaniel Dog</option>
	<option value="Anatolian Shepherd Dog">Anatolian Shepherd Dog</option>
	<option value="Australian Cattle Dog">Australian Cattle Dog</option>
	<option value="Australian Shepherd Dog">Australian Shepherd Dog</option>
	<option value="Australian Shepherd Mix Dog">Australian Shepherd Mix Dog</option>
	<option value="Australian Terrier Dog">Australian Terrier Dog</option>
	<option value="Basenji Dog">Basenji Dog</option>
	<option value="Basset Hound Dog">Basset Hound Dog</option>
	<option value="Beagle Dog">Beagle Dog</option>
	<option value="Beagle Mix Dog">Beagle Mix Dog</option>
	<option value="Bearded Collie Dog">Bearded Collie Dog</option>
	<option value="Beauceron Dog">Beauceron Dog</option>
	<option value="Bedlington Terrier Dog">Bedlington Terrier Dog</option>
	<option value="Belgian Malinois Dog">Belgian Malinois Dog</option>
	<option value="Belgian Sheepdog">Belgian Sheepdog</option>
	<option value="Belgian Tervuren Dog">Belgian Tervuren Dog</option>
	<option value="Bernese Mountain Dog">Bernese Mountain Dog</option>
	<option value="Bichon Frise Dog">Bichon Frise Dog</option>
	<option value="Black Labrador Dog">Black Labrador Dog</option>
	<option value="Black Russian Terrier Dog">Black Russian Terrier Dog</option>
	<option value="Bloodhound Dog">Bloodhound Dog</option>
	<option value="Blue Tick Beagle Dog">Blue Tick Beagle Dog</option>
	<option value="Boerboel Dog">Boerboel Dog</option>
	<option value="Bolognese Dog">Bolognese Dog</option>
	<option value="Border Collie Dog">Border Collie Dog</option>
	<option value="Border Collie Mix Dog">Border Collie Mix Dog</option>
	<option value="Border Terrier Dog">Border Terrier Dog</option>
	<option value="Borton Dog">Borton Dog</option>
	<option value="Borzoi Dog">Borzoi Dog</option>
	<option value="Boston Terrier Dog">Boston Terrier Dog</option>
	<option value="Boston Terrier Mix Dog">Boston Terrier Mix Dog</option>
	<option value="Bouvier Dog">Bouvier Dog</option>
	<option value="Boxer Dog">Boxer Dog</option>
	<option value="Boykin Spaniel Dog">Boykin Spaniel Dog</option>
	<option value="Briard Dog">Briard Dog</option>
	<option value="Brittany Spaniel Dog">Brittany Spaniel Dog</option>
	<option value="Brussels Griffon Dog">Brussels Griffon Dog</option>
	<option value="Bull Mastiff Dog">Bull Mastiff Dog</option>
	<option value="Bull Terrier Dog">Bull Terrier Dog</option>
	<option value="Bulldog">Bulldog</option>
	<option value="Cairn Terrier Dog">Cairn Terrier Dog</option>
	<option value="Canaan Dog">Canaan Dog</option>
	<option value="Cane Corso Dog">Cane Corso Dog</option>
	<option value="Catahoula Dog">Catahoula Dog</option>
	<option value="Cavalier King Charles Spaniel Dog">Cavalier King Charles Spaniel Dog</option>
	<option value="Chartpolski Dog">Chartpolski Dog</option>
	<option value="Chesapeake Bay Retriever Dog">Chesapeake Bay Retriever Dog</option>
	<option value="Chihuahua Dog">Chihuahua Dog</option>
	<option value="Chinese Crested Dog">Chinese Crested Dog</option>
	<option value="Chinese Pug Dog">Chinese Pug Dog</option>
	<option value="Chinook Dog">Chinook Dog</option>
	<option value="Chocolate Lab Dog">Chocolate Lab Dog</option>
	<option value="Chow Chow Dog">Chow Chow Dog</option>
	<option value="Chow Chow Mix Dog">Chow Chow Mix Dog</option>
	<option value="Clumber Spaniel Dog">Clumber Spaniel Dog</option>
	<option value="Cockapoo Dog">Cockapoo Dog</option>
	<option value="Cocker Spaniel Dog">Cocker Spaniel Dog</option>
	<option value="Collie Dog">Collie Dog</option>
	<option value="Coonhound Dog">Coonhound Dog</option>
	<option value="Corgi Dog">Corgi Dog</option>
	<option value="Coton De Tulear Dog">Coton De Tulear Dog</option>
	<option value="Cur Dog">Cur Dog</option>
	<option value="Curly-coated Retriever Dog">Curly-coated Retriever Dog</option>
	<option value="Dachshund Dog">Dachshund Dog</option>
	<option value="Dachshund Mix Dog">Dachshund Mix Dog</option>
	<option value="Daisy Dog">Daisy Dog</option>
	<option value="Dalmatian Dog">Dalmatian Dog</option>
	<option value="Dandie Dinmont Terrier Dog">Dandie Dinmont Terrier Dog</option>
	<option value="Doberman Pinscher Dog">Doberman Pinscher Dog</option>
	<option value="Dog Breed">Dog Breed</option>
	<option value="Dogo Argentino Dog">Dogo Argentino Dog</option>
	<option value="Dogue De Bordeaux Dog">Dogue De Bordeaux Dog</option>
	<option value="Duck Toller Dog">Duck Toller Dog</option>
	<option value="Dutch Shepherd">Dutch Shepherd</option>
	<option value="Elkhound Dog">Elkhound Dog</option>
	<option value="English Bull Dog">English Bull Dog</option>
	<option value="English Foxhound Dog">English Foxhound Dog</option>
	<option value="English Labrador">English Labrador</option>
	<option value="English Mastiff Dog">English Mastiff Dog</option>
	<option value="English Setter Dog">English Setter Dog</option>
	<option value="English Toy Spaniel Dog">English Toy Spaniel Dog</option>
	<option value="Entlebucher Sennehund Dog">Entlebucher Sennehund Dog</option>
	<option value="Field Spaniel Dog">Field Spaniel Dog</option>
	<option value="Fila Dog">Fila Dog</option>
	<option value="Flat-coated Retriever Dog">Flat-coated Retriever Dog</option>
	<option value="Fox Terrier Dog">Fox Terrier Dog</option>
	<option value="French Bulldog">French Bulldog</option>
	<option value="Galgo">Galgo</option>
	<option value="German Shepherd Dog">German Shepherd Dog</option>
	<option value="German Shepherd Mix Dog">German Shepherd Mix Dog</option>
	<option value="German Shorthaired Pointer Dog">German Shorthaired Pointer Dog</option>
	<option value="Giant Schnauzer Dog">Giant Schnauzer Dog</option>
	<option value="Glen Of Imaal Terrier">Glen Of Imaal Terrier</option>
	<option value="Golden Retriever Dog">Golden Retriever Dog</option>
	<option value="Goldendoodle Dog">Goldendoodle Dog</option>
	<option value="Gordon Setter Dog">Gordon Setter Dog</option>
	<option value="Grand Basset Griffon Vandeen Dog">Grand Basset Griffon Vandeen Dog</option>
	<option value="Grande Porgano Dog">Grande Porgano Dog</option>
	<option value="Great Dane Dog">Great Dane Dog</option>
	<option value="Great Pyrenees Dog">Great Pyrenees Dog</option>
	<option value="Greyhound Dog">Greyhound Dog</option>
	<option value="Harrier Dog">Harrier Dog</option>
	<option value="Havanese Dog">Havanese Dog</option>
	<option value="Heeler Dog">Heeler Dog</option>
	<option value="Hound Dog">Hound Dog</option>
	<option value="Hound Mix Dog">Hound Mix Dog</option>
	<option value="Husky And German Shepherd Dog">Husky And German Shepherd Dog</option>
	<option value="Husky Dog">Husky Dog</option>
	<option value="Husky Mix Dog">Husky Mix Dog</option>
	<option value="Icelandic Sheepdog">Icelandic Sheepdog</option>
	<option value="Irish Setter Dog">Irish Setter Dog</option>
	<option value="Irish Setter Mix Dog">Irish Setter Mix Dog</option>
	<option value="Irish Terrier Dog">Irish Terrier Dog</option>
	<option value="Irish Water Spaniel Dog">Irish Water Spaniel Dog</option>
	<option value="Irish Wolfhound Dog">Irish Wolfhound Dog</option>
	<option value="Italian Greyhound Dog">Italian Greyhound Dog</option>
	<option value="Jack Russell Terrier Dog">Jack Russell Terrier Dog</option>
	<option value="Jack Russell Terrier Mix Dog">Jack Russell Terrier Mix Dog</option>
	<option value="Japanese Chin Dog">Japanese Chin Dog</option>
	<option value="Jindo Dog">Jindo Dog</option>
	<option value="Karelian Bear Dog">Karelian Bear Dog</option>
	<option value="Keeshond Dog">Keeshond Dog</option>
	<option value="Kelpie Dog">Kelpie Dog</option>
	<option value="Kerry Blue Terrier Dog">Kerry Blue Terrier Dog</option>
	<option value="Komondor Dog">Komondor Dog</option>
	<option value="Kuvasz Dog">Kuvasz Dog</option>
	<option value="Labradoodle Dog">Labradoodle Dog</option>
	<option value="Labrador Retriever Dog">Labrador Retriever Dog</option>
	<option value="Labrador Retriever Mix Dog">Labrador Retriever Mix Dog</option>
	<option value="Labrit Dog">Labrit Dog</option>
	<option value="Lagotto Romagnolo Dog">Lagotto Romagnolo Dog</option>
	<option value="Lakeland Terrier Dog">Lakeland Terrier Dog</option>
	<option value="Leonberger Dog">Leonberger Dog</option>
	<option value="Lhasa Apso Dog">Lhasa Apso Dog</option>
	<option value="Longhaired Dachshund Dog">Longhaired Dachshund Dog</option>
	<option value="Lowchen Dog">Lowchen Dog</option>
	<option value="Malamute Dog">Malamute Dog</option>
	<option value="Maltese Dog">Maltese Dog</option>
	<option value="Maltese Mix Dog">Maltese Mix Dog</option>
	<option value="Maltipoo Dog">Maltipoo Dog</option>
	<option value="Manchester Terrier Dog">Manchester Terrier Dog</option>
	<option value="Maremma Dog">Maremma Dog</option>
	<option value="Mastiff Dog">Mastiff Dog</option>
	<option value="Miniature Longhaired Dachshund Dog">Miniature Longhaired Dachshund Dog</option>
	<option value="Miniature Pinscher Dog">Miniature Pinscher Dog</option>
	<option value="Miniature Schnauzer Dog">Miniature Schnauzer Dog</option>
	<option value="Mixed Dog Breed">Mixed Dog Breed</option>
	<option value="Newfoundland Dog">Newfoundland Dog</option>
	<option value="Norfolk Terrier Dog">Norfolk Terrier Dog</option>
	<option value="Norwegian Elkhound Dog">Norwegian Elkhound Dog</option>
	<option value="Norwich Terrier Dog">Norwich Terrier Dog</option>
	<option value="Old English Sheepdog">Old English Sheepdog</option>
	<option value="Ori Pei Dog">Ori Pei Dog</option>
	<option value="Other Dog">Other Dog</option>
	<option value="Otterhound Dog">Otterhound Dog</option>
	<option value="Papillon Dog">Papillon Dog</option>
	<option value="Peekapoo Dog">Peekapoo Dog</option>
	<option value="Pekingese Dog">Pekingese Dog</option>
	<option value="Petit Basset Griffon Vandeen Dog">Petit Basset Griffon Vandeen Dog</option>
	<option value="Petit Basset Griffon Vendeen Dog">Petit Basset Griffon Vendeen Dog</option>
	<option value="Pharaoh Hound Dog">Pharaoh Hound Dog</option>
	<option value="Picardy Dog">Picardy Dog</option>
	<option value="Pitbull Dog">Pitbull Dog</option>
	<option value="Pitbull Mix Dog">Pitbull Mix Dog</option>
	<option value="Plott Hound Dog">Plott Hound Dog</option>
	<option value="Pointer Dog">Pointer Dog</option>
	<option value="Polish Lowland Sheepdog">Polish Lowland Sheepdog</option>
	<option value="Pomeranian Dog">Pomeranian Dog</option>
	<option value="Poodle Dog">Poodle Dog</option>
	<option value="Poodle Mix Dog">Poodle Mix Dog</option>
	<option value="Poogle Dog">Poogle Dog</option>
	<option value="Porkie Dog">Porkie Dog</option>
	<option value="Portuguese Water Dog">Portuguese Water Dog</option>
	<option value="Presa Canario Dog">Presa Canario Dog</option>
	<option value="Pug Dog">Pug Dog</option>
	<option value="Puggle Dog">Puggle Dog</option>
	<option value="Puli Dog">Puli Dog</option>
	<option value="Rat Terrier Dog">Rat Terrier Dog</option>
	<option value="Red Queensland Heeler Dog">Red Queensland Heeler Dog</option>
	<option value="Rhodesian Ridgeback Dog">Rhodesian Ridgeback Dog</option>
	<option value="Rottweiler Dog">Rottweiler Dog</option>
	<option value="Rottweiler Mix Dog">Rottweiler Mix Dog</option>
	<option value="Rough Collie">Rough Collie</option>
	<option value="Saint Bernard Dog">Saint Bernard Dog</option>
	<option value="Saint Bernard Mix Dog">Saint Bernard Mix Dog</option>
	<option value="Saluki Dog">Saluki Dog</option>
	<option value="Samoyed Dog">Samoyed Dog</option>
	<option value="Schipperke Dog">Schipperke Dog</option>
	<option value="Schnauzer Dog">Schnauzer Dog</option>
	<option value="Schnoodle Dog">Schnoodle Dog</option>
	<option value="Scottish Deerhound Dog">Scottish Deerhound Dog</option>
	<option value="Scottish Terrier Dog">Scottish Terrier Dog</option>
	<option value="Sealyham Terrier Dog">Sealyham Terrier Dog</option>
	<option value="Shar-pei Dog">Shar-pei Dog</option>
	<option value="Shetland Sheepdog">Shetland Sheepdog</option>
	<option value="Shiba Inu Dog">Shiba Inu Dog</option>
	<option value="Shih Tzu Dog">Shih Tzu Dog</option>
	<option value="Shilo Shephard Dog">Shilo Shephard Dog</option>
	<option value="Siberian Husky Dog">Siberian Husky Dog</option>
	<option value="Silky Terrier Dog">Silky Terrier Dog</option>
	<option value="Skye Terrier Dog">Skye Terrier Dog</option>
	<option value="Smooth Collie Dog">Smooth Collie Dog</option>
	<option value="Smooth Fox Terrier Dog">Smooth Fox Terrier Dog</option>
	<option value="Spinone Italiano Dog">Spinone Italiano Dog</option>
	<option value="Spitz Dog">Spitz Dog</option>
	<option value="Springer Spaniel Dog">Springer Spaniel Dog</option>
	<option value="Squirrel Dog">Squirrel Dog</option>
	<option value="Standard Poodle Dog">Standard Poodle Dog</option>
	<option value="Standard Schnauzer Dog">Standard Schnauzer Dog</option>
	<option value="Sussex Spaniel Dog">Sussex Spaniel Dog</option>
	<option value="Swiss Mountain Dog">Swiss Mountain Dog</option>
	<option value="Terrier Dog">Terrier Dog</option>
	<option value="Tibetan Mastiff">Tibetan Mastiff</option>
	<option value="Tibetan Spaniel Dog">Tibetan Spaniel Dog</option>
	<option value="Tibetan Terrier Dog">Tibetan Terrier Dog</option>
	<option value="Timberwolf Dog">Timberwolf Dog</option>
	<option value="Toy Fox Terrier Dog">Toy Fox Terrier Dog</option>
	<option value="Toy Poodle Dog">Toy Poodle Dog</option>
	<option value="Unknown">Unknown</option>
	<option value="Vizsla Dog">Vizsla Dog</option>
	<option value="Walker Hound Dog">Walker Hound Dog</option>
	<option value="Weimaraner Dog">Weimaraner Dog</option>
	<option value="Weimaraner Mix Dog">Weimaraner Mix Dog</option>
	<option value="Welsh Terrier Dog">Welsh Terrier Dog</option>
	<option value="Westie Dog">Westie Dog</option>
	<option value="Wheaten Terrier Dog">Wheaten Terrier Dog</option>
	<option value="Whippet Dog">Whippet Dog</option>
	<option value="Wirehaired Dachshund Dog">Wirehaired Dachshund Dog</option>
	<option value="Wirehaired Pointing Griffon Dog">Wirehaired Pointing Griffon Dog</option>
	<option value="Yellow Lab Mix Dog">Yellow Lab Mix Dog</option>
	<option value="Yellow Labrador Dog">Yellow Labrador Dog</option>
	<option value="Yorkie Dog">Yorkie Dog</option>
	<option value="Yorkiepoo Dog">Yorkiepoo Dog</option>
	<option value="Yorkshire Terrier Mix Dog">Yorkshire Terrier Mix Dog</option>
</select>
        <select name="lstCatsBreed" id="lstCatsBreed" style="display: none">
	<option value="Cat Breed">Cat Breed</option>
	<option value="Abyssinian Cat">Abyssinian Cat</option>
	<option value="American Bobtail Cat">American Bobtail Cat</option>
	<option value="American Curl Cat">American Curl Cat</option>
	<option value="American Longhair Cat">American Longhair Cat</option>
	<option value="Angora Cat">Angora Cat</option>
	<option value="Balinese Cat">Balinese Cat</option>
	<option value="Bengal Cat">Bengal Cat</option>
	<option value="Birman Cat">Birman Cat</option>
	<option value="Black And White Cat">Black And White Cat</option>
	<option value="Blue Persian Cat">Blue Persian Cat</option>
	<option value="Blue Russian Cat">Blue Russian Cat</option>
	<option value="Bombay Cat">Bombay Cat</option>
	<option value="British Shorthair Cat">British Shorthair Cat</option>
	<option value="Brown Tabby Cat">Brown Tabby Cat</option>
	<option value="Burmese Cat">Burmese Cat</option>
	<option value="Calico Cat">Calico Cat</option>
	<option value="Chartreux Cat">Chartreux Cat</option>
	<option value="Cornish Rex Cat">Cornish Rex Cat</option>
	<option value="Devonshire Rex Cat">Devonshire Rex Cat</option>
	<option value="Domestic Longhair Cat">Domestic Longhair Cat</option>
	<option value="Domestic Shorthair Cat">Domestic Shorthair Cat</option>
	<option value="Egyptian Mau Cat">Egyptian Mau Cat</option>
	<option value="European Burmese Cat">European Burmese Cat</option>
	<option value="Exotic Shorthair Cat">Exotic Shorthair Cat</option>
	<option value="Grey Tabby Cat">Grey Tabby Cat</option>
	<option value="Havana Brown Cat">Havana Brown Cat</option>
	<option value="Hemmingway Cat">Hemmingway Cat</option>
	<option value="Himalayan Cat">Himalayan Cat</option>
	<option value="Japanese Bobtail Cat">Japanese Bobtail Cat</option>
	<option value="Javanese Cat">Javanese Cat</option>
	<option value="Koi Cat">Koi Cat</option>
	<option value="Korat Cat">Korat Cat</option>
	<option value="Lynx Cat">Lynx Cat</option>
	<option value="Maine Coon Cat">Maine Coon Cat</option>
	<option value="Manx Cat">Manx Cat</option>
	<option value="Mix Cat">Mix Cat</option>
	<option value="Mixed Cat Breed">Mixed Cat Breed</option>
	<option value="Munchkin Cat">Munchkin Cat</option>
	<option value="Nebelung Cat">Nebelung Cat</option>
	<option value="Norwegian Forest Cat">Norwegian Forest Cat</option>
	<option value="Ocicat">Ocicat</option>
	<option value="Orange Tabby Cat">Orange Tabby Cat</option>
	<option value="Oriental Cat">Oriental Cat</option>
	<option value="Other Cat Breed">Other Cat Breed</option>
	<option value="Persian Cat">Persian Cat</option>
	<option value="Pixie Bob Cat">Pixie Bob Cat</option>
	<option value="Ragamuffin Cat">Ragamuffin Cat</option>
	<option value="Ragdoll Cat">Ragdoll Cat</option>
	<option value="Red Tabby Cat">Red Tabby Cat</option>
	<option value="Rock Cat">Rock Cat</option>
	<option value="Russian Blue Cat">Russian Blue Cat</option>
	<option value="Savannah Cat">Savannah Cat</option>
	<option value="Scottish Fold Cat">Scottish Fold Cat</option>
	<option value="Short Tortoise Shell Cat">Short Tortoise Shell Cat</option>
	<option value="Siamese Cat">Siamese Cat</option>
	<option value="Singapura Cat">Singapura Cat</option>
	<option value="Snowshoe Cat">Snowshoe Cat</option>
	<option value="Sokoke Cat">Sokoke Cat</option>
	<option value="Somali Cat">Somali Cat</option>
	<option value="Sphynx Cat">Sphynx Cat</option>
	<option value="Tabby Cat">Tabby Cat</option>
	<option value="Tabby Cat">Tabby Cat</option>
	<option value="Tonkinese Cat">Tonkinese Cat</option>
	<option value="Turkish Angora Cat">Turkish Angora Cat</option>
	<option value="Turkish Van Cat">Turkish Van Cat</option>
	<option value="Tuxedo Cat">Tuxedo Cat</option>
	<option value="Unknown">Unknown</option>
</select>
        
        
        <input name="txtBreed" type="hidden" id="txtBreed" style="width: 96px" value="Unknown" />
    

        <script type="text/javascript">

            var $dataXml = "";
            var PetID = "";
            var rxToken = "";
            var poid = "";
            var scid = "";
            var petXML = "";
            $(document).ready(function () {
                PetID = getParameterByName("PetID");
                scid = getParameterByName("scid");
                rxToken = parent.parent.getParameterByName("rxToken");
                poid = parent.parent.getParameterByName("poid");

                $dataXml = $(parent.parent.$dataXml);

                if (PetID != "")
                    loadPet(PetID);
                else
                {
                    //p1 = $($.parseXML(p)).find("Pet")
                    
                    p = "<Pet><ID></ID><CustomerId></CustomerId><PetName></PetName><PetOwner></PetOwner><PetType></PetType><PetBreed></PetBreed><PetGender></PetGender><PetWeight></PetWeight><PetAllergies></PetAllergies><PetMedications></PetMedications><PetConditions></PetConditions><PetDateOfBirth></PetDateOfBirth><PetIsPregnant></PetIsPregnant><PetID></PetID></Pet>";
                    petXML = $($.parseXML(p)).find("Pet");
                }

            });

            function loadPet(PetID)
            {
                $dataXml.find("Pets Pet").each(function () {

                    if ($(this).find("PetID").html() == PetID) {
                        petXML = $(this);
                        $("#txtPetName").val($(this).find("PetName").html());
                        $("#txtPetOwner").val($(this).find("PetOwner").html());
                        $("#lstPetType").val($(this).find("PetType").html());
                        $("#lstBreed").val($(this).find("PetBreed").html());

                        if ($(this).find("PetGender").html() == "f")
                            $("#rbtnGender_0").prop("checked", true);
                        else if ($(this).find("PetGender").html() == "m")
                            $("#rbtnGender_1").prop("checked", true);

                        if ($(this).find("PetIsPregnant").html() == "y")
                            $("#chkIsPregnant").prop("checked", true);
                        else
                            $("#chkIsPregnant").prop("checked", false);

                        $("#txtWeight").val($(this).find("PetWeight").html());
                        //$("#txtDateOfBirth").val($(this).find("PetDateOfBirth").html()); //format??

                        var strDate = $(this).find("PetDateOfBirth").html();
                        var date = new Date(strDate);
                        if (date != null)
                        {
                            var monthNum = date.getMonth();
                            $("#lstPetDOBDay").val(date.getDate());
                            $("#lstPetDOBMonth").val(monthNum);
                            $("#lstPetDOBYear").val(date.getFullYear());
                        }
                        //alert(date.getFullYear());
                        //alert(date.getMonth());
                        //alert(date.getDate());
                        //var parsedDate = date.getFullYear() + "-" + date.getMonth() + "-" + date.getDate();

                        var ddlDay = $("#lstPetDOBDay");
                        var ddlMonth = $("#lstPetDOBMonth");
                        var ddlYear = $("#lstPetDOBYear");

                        $("#txtTakingMedications").val($(this).find("PetMedications").html());
                        $("#txtMedicalConditions").val($(this).find("PetConditions").html());
                        $("#txtMedicationAllergies").val($(this).find("PetAllergies").html());

                    }
                });

            }
            $("#btnCancel").click(function () {
             
                $("#GB_Close", top.document).click();
                event.preventDefault();
            });


            $("#frmMyPets").submit(function (event) {

                event.preventDefault();

                $(petXML).find("PetName").html($("#txtPetName").val());
                $(petXML).find("PetOwner").html($("#txtPetOwner").val());
                $(petXML).find("PetType").html($("#lstPetType").val());

                if ($("#txtPetName").val().trim() == "")
                {
                    alert("Pet name is required");
                    return false;
                }

                if ($("#txtPetOwner").val().trim() == "") {
                    alert("Pet owner is required");
                    return false;
                }
                
                if ($("#lstPetType").val().trim() == "" || $("#lstPetType").val().trim() == "Pet Type") {
                    alert("Pet type is required");
                    return false;
                }

                $(petXML).find("PetBreed").html($("#lstBreed").val());

                $(petXML).find("PetGender").html($("input[name='rbtnGender']:checked").val());

                if ($('#chkIsPregnant').is(":checked")) {
                    // it is checked
                    $(petXML).find("PetIsPregnant").html("y");
                }
                else {
                    $(petXML).find("PetIsPregnant").html("n");
                }

                $(petXML).find("PetWeight").html($("#txtWeight").val());

                var ddlDay = $("#lstPetDOBDay");
                var ddlMonth = $("#lstPetDOBMonth");
                var ddlYear = $("#lstPetDOBYear");

                // check date was selected
                if (ddlDay[0].selectedIndex == 0 ||
                    ddlMonth[0].selectedIndex == 0 ||
                    ddlYear[0].selectedIndex == 0) {
                    alert("Invalid date.  Date is required!");
                    return false;
                }

                // check date is valid
                var date = new Date();
                date.setFullYear(ddlYear.val(), ddlMonth.val(), ddlDay.val());
                //date.setFullYear(2017, 1, 31);

                //alert("date is(3): " + date);

                //var inputDate = ddlYear.val() + "-" + (ddlMonth.val() - 1) + "-" + ddlDay.val();
                //var parsedDate = date.getFullYear() + "-0" + (date.getMonth() + 1) + "-0" + date.getDate() + " 00:00";
                var parsedDate = (date.getMonth() + 1) + "/" + date.getDate() + "/" + date.getFullYear();
                // the parsed date will only match the input date if the input date is valid
                if (date == null || parsedDate.length < 8) {
                    alert("date is invalid: " + parsedDate);
                    return false;
                }
                else {
                    //alert('date is valid: ' + parsedDate);
                    $(petXML).find("PetDateOfBirth").html(parsedDate); //format??
                }

                $(petXML).find("PetMedications").html($("#txtTakingMedications").val());
                $(petXML).find("PetConditions").html($("#txtMedicalConditions").val());
                $(petXML).find("PetAllergies").html($("#txtMedicationAllergies").val());

                var webSrv = "";
                if (PetID == "") {
                    webSrv = "AddPet";
                }
                else
                {
                    webSrv = "editPet";
                }
              
                //var params = { str_rxToken: rxToken, poid: poid, xml: "<RxInfo>"+$dataXml.find("RxInfo").html()+"</RxInfo>" };
                var params = { str_rxToken: rxToken, poid: poid, xml: "<Pet>" + $(petXML).html() + "</Pet>", CustomerID:$dataXml.find("CustomerID").html(), CustomerName:$dataXml.find("CustomerName").html() };
                
                var result = callWebServiceHL(params, webSrv);
                if (result.msg == "success")
                {
                    if ($(result.result).find("HL_errors").length) {
                        alert($(result.result).find("HL_errors").html());
                    }
                    else {
                        /*parent.parent.loadData(rxToken, poid);
                        $("#GB_Close", top.document).click();*/
                        parent.parent.loadData1();
                    }
                }
                else
                {
                    alert("err/fail - result: " + result.msg);
                }



            });



        </script>

    </form>

</body>
</html>
