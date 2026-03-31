function DetailModal(src,width,height){
		//alert('a');
    styles = 'dialogWidth=' + width + 'px;dialogHeight=' + height + 'px;dialogTop=100px;dialogLeft=150px;status=no;help=no;resizable=yes;';
		//alert(styles)
		//alert(src)
		window.showModalDialog(src,window,styles); 
		
		//src = path+"product_detail.asp?Qid="+Qid;
		//winstyle = "height=500,width=482,status=yes,toolbar=no,menubar=no,location=no,scrollbars=yes,top=20,left=20";
		//window.open(src,'detail',winstyle);
		
	}
		function _DetailModal(src,width,height){
	//	alert("a")

//alert(src)
		styles = 'dialogWidth='+width+'px;dialogHeight='+height+'px;dialogTop=150px;dialogLeft=250px;status=no;help=no;';
		window.showModalDialog(src,window,styles); 

		//winstyle = "height='+height+',width='+width+',status=yes,toolbar=no,menubar=no,location=no,scrollbars=yes,top=20,left=20";
		//window.open(src,'detail',winstyle);

	
	}
function DetailModalGetValue(src,width,height,strobject){
		styles = 'dialogWidth='+width+'px;dialogHeight='+height+'px;dialogTop=150px;dialogLeft=250px;status=no;help=no;';
		//alert(strobject)
		sp_param = strobject.split("$");
		
		for(i=0;i<=sp_param.length;i++)
		{
			//alert(eval('document.all.'+sp_param[i]+'.value'))
		}
		window.showModalDialog(src,window,styles); 		
	}
	
function DetailModalParam(src,values,width,height){
		styles = 'dialogWidth='+width+'px;dialogHeight='+height+'px;dialogTop=150px;dialogLeft=250px;status=no;help=no;';
		sp_param = values.split("$");
			
		src = src+"-\?-params="+values
	//alert(src)
		var ar = new Array(window,  sp_param[1]);
		window.showModalDialog(src,ar,styles); 	
	
	}
	
function winpopup(src,width,height) {
    open(src, "popup", "width=" + width + " ,height=" + height + ",location=0,resiable=0, Status=yes,menubar=0,scrollbars=yes,resizable=yes");	
}

function formatCurrency(num,dot) {
			num = num.toString().replace(/\$|\,/g,'');
			if(isNaN(num))
						num = "0";
						sign = (num == (num = Math.abs(num)));
						num = Math.floor(num*100+0.50000000001);
						cents = num%100;
						num = Math.floor(num/100).toString();
			if(cents<10)
				cents = "0" + cents;
			for (var i = 0; i < Math.floor((num.length-(1+i))/3); i++)
						num = num.substring(0,num.length-(4*i+3))+','+
						num.substring(num.length-(4*i+3));
						if (dot == 1)
						{
						return (((sign)?'':'-') + num);
						}
						else
						{
						return (((sign)?'':'-') + num + '.' + cents);
						}
			}
			
function changetomoney(data)
			{
				rep_data = data.replace(",",'')
				return rep_data
			}


  function TrimCheck(key)
		{
			sp =key.split(" ");
				ch = 0
			 	for (st = 0;st<sp.length;st++){
					if (sp[st] == ""){
						ch++;
					}
				}
				if (eval(sp.length) ==eval(ch)){
							return true;}
				else{
							return false;}
		}
  function check_email(e) {
			ok = "1234567890qwertyuiop[]asdfghjklzxcvbnm.@-_QWERTYUIOPASDFGHJKLZXCVBNM";
			for(i=0; i < e.length ;i++){
			if(ok.indexOf(e.charAt(i))<0){ 
			return (false);
			}	
			} 
			if (document.images) {
			re = /(@.*@)|(\.\.)|(^\.)|(^@)|(@$)|(\.$)|(@\.)/;
			re_two = /^.+\@(\[?)[a-zA-Z0-9\-\.]+\.([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/;
			if (!e.match(re) && e.match(re_two)) {
			return (-1);		
			} 
			}
			}

  
function WarnInput(key,name)
	{
			alert(" Please Insert "+ name +"")
			key.focus();
	}		
	
function Warncheck(key,name)
	{
			alert(" Please check "+ name +" again !! ")
			key.focus();
	}		
	
function Warnselbox(key,name)
	{
			alert(" Please select "+ name +"  ")
			key.focus();
	}
	
	function ClearValue(obj) {
		for (i=0;i<obj.elements.length;i++) {
			if (obj.elements[i].type == 'select-one') {
				obj.elements[i].selectedIndex = 0;
			} else if(obj.elements[i].type == 'text') {
				obj.elements[i].value = '';
			} else if(obj.elements[i].type == 'textarea') {
				obj.elements[i].value = '';
			} 
		}
	}
	function ClearMultiObject(){
		var obj;
		for(i=0;i<ClearMultiObject.arguments.length;i++){
			obj = document.getElementById(arguments[i]);
			if(obj.id.indexOf('lbl') > -1)
				obj.innerHTML='';
			else if(obj.id.indexOf('txt') > -1)
				obj.value='';
		}	
	}
	
/*Function name :isDate(s,f) */ 
/*Usage of this function :To check s is a valid format */ 
/*Input parameter required:s=input string */ 
/* f=input string format */ 
/* =1,in mm/dd/yyyy format */ 
/* else in dd/mm/yyyy */ 
/*Return value :if is a valid date return 1 */ 
/* else return 0 */ 
/*Function required :isPositiveInteger() */ 
/**********************************************************************/ 
function isDate(d,f) 
{
var s=d;
var f=0;
var a1=s.split("/"); 
var a2=s.split("/"); 
var e=true; 
if ((a1.length!=3) && (a2.length!=3)) 
{ 
	e=false; 
} 
else 
{if (a1.length==3) 
var na=a1; 
if (a2.length==3) 
var na=a1; 
	if (f==1) 
	{var d=na[1],m=na[0]; 
	} 
	else 
	{var d=na[0],m=na[1]; 
	} 
	var y=na[2]; 

	if (((e) && (y<1000)||y.length>4)) 
		e=false 
	if (e) 
	{ 
		v=new Date(m+"/"+d+"/"+y); 
		if (v.getMonth()!=m-1) 
			e=false; 
		} 
	//} 
	else 
	{ 
		e=false; 
	} 
	} 
	return e 
	} 
function checkDate(d) 
{ 
var s=d.value; 
//alert(s);
if (isDate(s,0)) //dd/mm/yyyy format 
return true; 
else 
    //alert("วันที่ไม่ถูกต้อง!"); 
return false; 

} 
// format รหัสพนักงาน
function pidMask(perid){	
    var k_perid = perid.value;
    //alert(k_perid);
    if (k_perid.length < 10)	 {			 			
        var sMask = '01234567890';
        var KeyTyped = String.fromCharCode(window.event.keyCode);
        var srcObject = window.event.srcElement;
        if (sMask.indexOf(KeyTyped.toString()) == -1){
            window.event.keyCode = 0;
            _ret = false;
        }
        frigger = perid.value;
        keyCount = perid.value.length;
        var tmpStr = '';
        keyEntered = KeyTyped;
        keyCount++;
        switch (keyCount){
            case 2:
                tmpStr += srcObject.value;
		        srcObject.value = tmpStr;
		        break;
            case 3:
                srcObject.value += '-';
		        break;
            case 8:
                srcObject.value += '-';
                break;
        }
    } 
}

// format จำนวนเงิน
function formatMoney(inum){  // ฟังก์ชันสำหรับแปลงค่าตัวเลขให้อยู่ในรูปแบบ เงิน

    var s_inum=new String(inum);
    var s_inumInt = s_inum.split(".");
    if (s_inumInt.length != 0) {

        var l_inum = s_inumInt[0].length;
        var n_inum = "";
        for (i = 0; i < l_inum; i++) {
            if (parseInt(l_inum - i) % 3 == 0) {
                if (i == 0) {
                    n_inum += s_inum.charAt(i);
                } else {
                    n_inum += "," + s_inum.charAt(i);
                }
            } else {
                n_inum += s_inum.charAt(i);
            }
        }
        if (s_inumInt[1] != undefined) {
            n_inum += "." + s_inumInt[1];
        }

    } else {
    n_inum = 0;
}

n_inum = formatCurrency(n_inum,2)
    return n_inum;
}
    
function addComma(args){

    var s_inum = new String(args.value);
    var n_inum = new String(s_inum.replace(/,/gi, ""));
    var s_mark = n_inum.split("-", n_inum);
    var n_inum2 = new String(n_inum.replace(/-/gi, ""));
    
    if (!isNaN(n_inum2) == true) {

        if(s_mark[1]!=undefined){
            args.value = "-"+formatMoney(n_inum2);
        }
        else{
            args.value = formatMoney(n_inum2);
        }
    }
}


//JS สำหรับ ไม่ให้พิมพ์ตัวอักษรพิเศษ ยกเว้น จุด
function check_char(elm) {
    if (!elm.value.match(/^[ก-๙a-z0-9.]+$/i) && elm.value.length > 0) {
        alert('ไม่สามารถใช้ตัวอักษรพิเศษได้');
        elm.value = '';
    }
}

// JS สำหรับ ไม่ให้ใช้ Keyborad ตัวอักษร ,Number only
//function onlyNumber() {
//    if ((window.event.keyCode < 48) || (window.event.keyCode > 57)) 
//    { return false; }
//}

//old = inputOnlyNumbers
function onlyNumber(evt) {
    var e = window.event || evt; // for trans-browser compatibility  
    var charCode = e.which || e.keyCode;
    if ((charCode > 45 && charCode < 58) || charCode == 8) {
        return true;
    }
    return false;
}


function numericOnly(elementRef) {
    var keyCodeEntered = (event.which) ? event.which : (window.event.keyCode) ? window.event.keyCode : -1;

    // Un-comment to discover a key that I have forgotten to take into account...
    //alert(keyCodeEntered);

    if ((keyCodeEntered >= 48) && (keyCodeEntered <= 57)) {
        return true;
    }
    // '+' sign...
    else if (keyCodeEntered == 43) {
        // Allow only 1 plus sign ('+')...
        if ((elementRef.value) && (elementRef.value.indexOf('+') >= 0))
            return false;
        else
            return true;
    }
    // '-' sign...
    else if (keyCodeEntered == 45) {
        // Allow only 1 minus sign ('-')...
        if ((elementRef.value) && (elementRef.value.indexOf('-') >= 0))
            return false;
        else
            return true;
    }
    // '.' decimal point...
    else if (keyCodeEntered == 46) {
        // Allow only 1 decimal point ('.')...
        if ((elementRef.value) && (elementRef.value.indexOf('.') >= 0))
            return false;
        else
            return true;
    }

    return false;
}

function chk_txt(chk, txt) {
    if (chk.checked) {
        txt.disabled = false;
        txt.focus();
    } else {
    txt.disabled = true;
    }
}
// clear comma
function clearString(rawstring) {

    var cstring = rawstring.replace(/[^\d\.\-\ ]/g, '');
    //var cstring = rawstring.replace(",", "")
    return cstring;
}

function fRemoveComma(num) {
  var cstring = num;
   while (cstring.indexOf(",") != -1) {
       cstring = cstring.replace(",", "");
   }
   return cstring;
}

// รูปแบบ comma เรียกจาก javascript p.BracnhInsulance
function numberWithCommas(x) {
    x = x.toString();
    var pattern = /(-?\d+)(\d{3})/;
    while (pattern.test(x))
        x = x.replace(pattern, "$1,$2");
    return formatMoney(x);
}

// รูปแบบ comma เรียกจาก javascript p.BracnhInsulance
// KanthiraN
function numberFormat(x) {
    y = x.value.toString();
    var pattern = /(-?\d+)(\d{3})/;
    while (pattern.test(y))
        y = y.replace(pattern, "$1,$2");
        x.value = y
        return x
    }

// Create By Kanthiran 13/03/2558
// ขยาย textbox ตามขนาดอักษรที่กรอกลงไป

function changeSize(textbox) {
    textbox.size=textbox.value.length
}

function expand(f) {
    // f.size=f.size+1
    if (even.keyCode == 8) {
        f.size--;

    } else if (event.keyCode != 37 && event.keyCode != 38) {
    f.size++;
        
    }
}


