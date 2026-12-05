using System;
using System.Collections.Generic;
using System.Text;

namespace OVIAXON.Infrastructure.Common.Constants
{
    public class CountryCodes
    {

        public static readonly IReadOnlyDictionary<string, string[]> CallingCodeToIsoAlpha2 =
            new Dictionary<string, string[]>
            {


                // ============================================================
                // North America / NANP
                // ============================================================

                ["1"] = ["US","CA","AG","AI","AS",
            "BB","BM","BS","DM","DO",
            "GD","GU","JM","KN","KY",
            "LC","MP","MS","PR","SX",
            "TC","TT","VC","VG","VI","UM"],


                // ============================================================
                // Africa
                // ============================================================

                ["20"] = ["EG"],

                ["211"] = ["SS"],
                ["212"] = ["MA", "EH"],
                ["213"] = ["DZ"],

                ["216"] = ["TN"],

                ["218"] = ["LY"],

                ["220"] = ["GM"],
                ["221"] = ["SN"],
                ["222"] = ["MR"],
                ["223"] = ["ML"],
                ["224"] = ["GN"],
                ["225"] = ["CI"],
                ["226"] = ["BF"],
                ["227"] = ["NE"],
                ["228"] = ["TG"],
                ["229"] = ["BJ"],
                ["230"] = ["MU"],
                ["231"] = ["LR"],
                ["232"] = ["SL"],
                ["233"] = ["GH"],
                ["234"] = ["NG"],
                ["235"] = ["TD"],
                ["236"] = ["CF"],
                ["237"] = ["CM"],
                ["238"] = ["CV"],
                ["239"] = ["ST"],
                ["240"] = ["GQ"],
                ["241"] = ["GA"],
                ["242"] = ["CG"],
                ["243"] = ["CD"],
                ["244"] = ["AO"],
                ["245"] = ["GW"],
                ["246"] = ["IO"],
                ["247"] = ["AC"],
                ["248"] = ["SC"],
                ["249"] = ["SD"],
                ["250"] = ["RW"],
                ["251"] = ["ET"],
                ["252"] = ["SO"],
                ["253"] = ["DJ"],
                ["254"] = ["KE"],
                ["255"] = ["TZ"],
                ["256"] = ["UG"],
                ["257"] = ["BI"],
                ["258"] = ["MZ"],

                ["260"] = ["ZM"],
                ["261"] = ["MG"],
                ["262"] = ["RE", "YT"],
                ["263"] = ["ZW"],
                ["264"] = ["NA"],
                ["265"] = ["MW"],
                ["266"] = ["LS"],
                ["267"] = ["BW"],
                ["268"] = ["SZ"],
                ["269"] = ["KM"],

                ["27"] = ["ZA"],

                ["290"] = ["SH", "TA", "AC"],
                ["291"] = ["ER"],


                // ============================================================
                // Europe
                // ============================================================

                ["30"] = ["GR"],
                ["31"] = ["NL"],
                ["32"] = ["BE"],
                ["33"] = ["FR"],
                ["34"] = ["ES"],

                ["350"] = ["GI"],
                ["351"] = ["PT"],
                ["352"] = ["LU"],
                ["353"] = ["IE"],
                ["354"] = ["IS"],
                ["355"] = ["AL"],
                ["356"] = ["MT"],
                ["357"] = ["CY"],
                ["358"] = ["FI", "AX"],
                ["359"] = ["BG"],

                ["36"] = ["HU"],

                ["370"] = ["LT"],
                ["371"] = ["LV"],
                ["372"] = ["EE"],
                ["373"] = ["MD"],
                ["374"] = ["AM"],
                ["375"] = ["BY"],
                ["376"] = ["AD"],
                ["377"] = ["MC"],
                ["378"] = ["SM"],
                ["379"] = ["VA"],
                ["380"] = ["UA"],
                ["381"] = ["RS"],
                ["382"] = ["ME"],

                // Kosovo - user assigned ISO
                ["383"] = ["XK"],

                ["385"] = ["HR"],
                ["386"] = ["SI"],
                ["387"] = ["BA"],
                ["389"] = ["MK"],

                ["39"] = ["IT", "VA"],
                ["40"] = ["RO"],
                ["41"] = ["CH"],

                ["420"] = ["CZ"],
                ["421"] = ["SK"],

                ["423"] = ["LI"],

                ["43"] = ["AT"],
                ["44"] = ["GB", "GG", "IM", "JE"],
                ["45"] = ["DK"],
                ["46"] = ["SE"],
                ["47"] = ["NO", "SJ"],
                ["48"] = ["PL"],
                ["49"] = ["DE"],


                // ============================================================
                // Russia / Asia
                // ============================================================

                ["7"] = ["RU", "KZ"],

                ["81"] = ["JP"],
                ["82"] = ["KR"],
                ["84"] = ["VN"],
                ["86"] = ["CN"],

                ["90"] = ["TR"],
                ["91"] = ["IN"],
                ["92"] = ["PK"],
                ["93"] = ["AF"],
                ["94"] = ["LK"],
                ["95"] = ["MM"],

                ["98"] = ["IR"],

                ["960"] = ["MV"],
                ["961"] = ["LB"],
                ["962"] = ["JO"],
                ["963"] = ["SY"],
                ["964"] = ["IQ"],
                ["965"] = ["KW"],
                ["966"] = ["SA"],
                ["967"] = ["YE"],
                ["968"] = ["OM"],

                ["970"] = ["PS"],
                ["971"] = ["AE"],
                ["972"] = ["IL"],
                ["973"] = ["BH"],
                ["974"] = ["QA"],
                ["975"] = ["BT"],
                ["976"] = ["MN"],
                ["977"] = ["NP"],

                ["992"] = ["TJ"],
                ["993"] = ["TM"],
                ["994"] = ["AZ"],
                ["995"] = ["GE"],
                ["996"] = ["KG"],
                ["998"] = ["UZ"],


                // ============================================================
                // South America
                // ============================================================

                ["500"] = ["FK"],
                ["501"] = ["BZ"],
                ["502"] = ["GT"],
                ["503"] = ["SV"],
                ["504"] = ["HN"],
                ["505"] = ["NI"],
                ["506"] = ["CR"],
                ["507"] = ["PA"],
                ["508"] = ["PM"],
                ["509"] = ["HT"],

                ["51"] = ["PE"],
                ["52"] = ["MX"],
                ["53"] = ["CU"],
                ["54"] = ["AR"],
                ["55"] = ["BR"],
                ["56"] = ["CL"],
                ["57"] = ["CO"],
                ["58"] = ["VE"],

                ["590"] = ["GP", "BL", "MF"],
                ["591"] = ["BO"],
                ["592"] = ["GY"],
                ["593"] = ["EC"],
                ["594"] = ["GF"],
                ["595"] = ["PY"],
                ["596"] = ["MQ"],
                ["597"] = ["SR"],
                ["598"] = ["UY"],
                ["599"] = ["CW", "BQ"],


                // ============================================================
                // Oceania
                // ============================================================

                ["60"] = ["MY"],
                ["61"] = ["AU", "CC", "CX"],
                ["62"] = ["ID"],
                ["63"] = ["PH"],
                ["64"] = ["NZ", "PN"],
                ["65"] = ["SG"],
                ["66"] = ["TH"],

                ["670"] = ["TL"],
                ["671"] = ["GU"],
                ["672"] = ["NF", "AQ"],
                ["673"] = ["BN"],
                ["674"] = ["NR"],
                ["675"] = ["PG"],
                ["676"] = ["TO"],
                ["677"] = ["SB"],
                ["678"] = ["VU"],
                ["679"] = ["FJ"],
                ["680"] = ["PW"],
                ["681"] = ["WF"],
                ["682"] = ["CK"],
                ["683"] = ["NU"],
                ["685"] = ["WS"],
                ["686"] = ["KI"],
                ["687"] = ["NC"],
                ["688"] = ["TV"],
                ["689"] = ["PF"],
                ["690"] = ["TK"],
                ["691"] = ["FM"],
                ["692"] = ["MH"],

            };

        
        public static readonly IReadOnlyDictionary<string, string> IsoAlpha2ToCountryName =
            new Dictionary<string, string>
            {

                // ============================================================
                // A
                // ============================================================

                ["AD"] = "ANDORRA",
                ["AE"] = "UNITED ARAB EMIRATES",
                ["AF"] = "AFGHANISTAN",
                ["AG"] = "ANTIGUA AND BARBUDA",
                ["AI"] = "ANGUILLA",
                ["AL"] = "ALBANIA",
                ["AM"] = "ARMENIA",
                ["AO"] = "ANGOLA",
                ["AQ"] = "ANTARCTICA",
                ["AR"] = "ARGENTINA",
                ["AS"] = "AMERICAN SAMOA",
                ["AT"] = "AUSTRIA",
                ["AU"] = "AUSTRALIA",
                ["AW"] = "ARUBA",
                ["AX"] = "ÅLAND ISLANDS",
                ["AZ"] = "AZERBAIJAN",


                // ============================================================
                // B
                // ============================================================

                ["BA"] = "BOSNIA AND HERZEGOVINA",
                ["BB"] = "BARBADOS",
                ["BD"] = "BANGLADESH",
                ["BE"] = "BELGIUM",
                ["BF"] = "BURKINA FASO",
                ["BG"] = "BULGARIA",
                ["BH"] = "BAHRAIN",
                ["BI"] = "BURUNDI",
                ["BJ"] = "BENIN",
                ["BL"] = "SAINT BARTHÉLEMY",
                ["BM"] = "BERMUDA",
                ["BN"] = "BRUNEI DARUSSALAM",
                ["BO"] = "BOLIVIA, PLURINATIONAL STATE OF",
                ["BQ"] = "BONAIRE, SINT EUSTATIUS AND SABA",
                ["BR"] = "BRAZIL",
                ["BS"] = "BAHAMAS",
                ["BT"] = "BHUTAN",
                ["BV"] = "BOUVET ISLAND",
                ["BW"] = "BOTSWANA",
                ["BY"] = "BELARUS",
                ["BZ"] = "BELIZE",


                // ============================================================
                // C
                // ============================================================

                ["CA"] = "CANADA",
                ["CC"] = "COCOS (KEELING) ISLANDS",
                ["CD"] = "CONGO, THE DEMOCRATIC REPUBLIC OF THE",
                ["CF"] = "CENTRAL AFRICAN REPUBLIC",
                ["CG"] = "CONGO",
                ["CH"] = "SWITZERLAND",
                ["CI"] = "CÔTE D'IVOIRE",
                ["CK"] = "COOK ISLANDS",
                ["CL"] = "CHILE",
                ["CM"] = "CAMEROON",
                ["CN"] = "CHINA",
                ["CO"] = "COLOMBIA",
                ["CR"] = "COSTA RICA",
                ["CU"] = "CUBA",
                ["CV"] = "CABO VERDE",
                ["CW"] = "CURAÇAO",
                ["CX"] = "CHRISTMAS ISLAND",
                ["CY"] = "CYPRUS",
                ["CZ"] = "CZECHIA",

                // ============================================================
                // D
                // ============================================================

                ["DE"] = "GERMANY",
                ["DJ"] = "DJIBOUTI",
                ["DK"] = "DENMARK",
                ["DM"] = "DOMINICA",
                ["DO"] = "DOMINICAN REPUBLIC",
                ["DZ"] = "ALGERIA",


                // ============================================================
                // E
                // ============================================================

                ["EC"] = "ECUADOR",
                ["EE"] = "ESTONIA",
                ["EG"] = "EGYPT",
                ["EH"] = "WESTERN SAHARA",
                ["ER"] = "ERITREA",
                ["ES"] = "SPAIN",
                ["ET"] = "ETHIOPIA",


                // ============================================================
                // F
                // ============================================================

                ["FI"] = "FINLAND",
                ["FJ"] = "FIJI",
                ["FK"] = "FALKLAND ISLANDS (MALVINAS)",
                ["FM"] = "MICRONESIA, FEDERATED STATES OF",
                ["FO"] = "FAROE ISLANDS",
                ["FR"] = "FRANCE",


                // ============================================================
                // G
                // ============================================================

                ["GA"] = "GABON",
                ["GB"] = "UNITED KINGDOM",
                ["GD"] = "GRENADA",
                ["GE"] = "GEORGIA",
                ["GF"] = "FRENCH GUIANA",
                ["GG"] = "GUERNSEY",
                ["GH"] = "GHANA",
                ["GI"] = "GIBRALTAR",
                ["GL"] = "GREENLAND",
                ["GM"] = "GAMBIA",
                ["GN"] = "GUINEA",
                ["GP"] = "GUADELOUPE",
                ["GQ"] = "EQUATORIAL GUINEA",
                ["GR"] = "GREECE",
                ["GS"] = "SOUTH GEORGIA AND THE SOUTH SANDWICH ISLANDS",
                ["GT"] = "GUATEMALA",
                ["GU"] = "GUAM",
                ["GW"] = "GUINEA-BISSAU",
                ["GY"] = "GUYANA",


                // ============================================================
                // H
                // ============================================================

                ["HK"] = "HONG KONG",
                ["HM"] = "HEARD ISLAND AND MCDONALD ISLANDS",
                ["HN"] = "HONDURAS",
                ["HR"] = "CROATIA",
                ["HT"] = "HAITI",
                ["HU"] = "HUNGARY",

                // ============================================================
                // I
                // ============================================================

                ["ID"] = "INDONESIA",
                ["IE"] = "IRELAND",
                ["IL"] = "ISRAEL",
                ["IM"] = "ISLE OF MAN",
                ["IN"] = "INDIA",
                ["IO"] = "BRITISH INDIAN OCEAN TERRITORY",
                ["IQ"] = "IRAQ",
                ["IR"] = "IRAN, ISLAMIC REPUBLIC OF",
                ["IS"] = "ICELAND",
                ["IT"] = "ITALY",


                // ============================================================
                // J
                // ============================================================

                ["JE"] = "JERSEY",
                ["JM"] = "JAMAICA",
                ["JO"] = "JORDAN",
                ["JP"] = "JAPAN",


                // ============================================================
                // K
                // ============================================================

                ["KE"] = "KENYA",
                ["KG"] = "KYRGYZSTAN",
                ["KH"] = "CAMBODIA",
                ["KI"] = "KIRIBATI",
                ["KM"] = "COMOROS",
                ["KN"] = "SAINT KITTS AND NEVIS",
                ["KP"] = "KOREA, DEMOCRATIC PEOPLE'S REPUBLIC OF",
                ["KR"] = "KOREA, REPUBLIC OF",
                ["KW"] = "KUWAIT",
                ["KY"] = "CAYMAN ISLANDS",
                ["KZ"] = "KAZAKHSTAN",


                // ============================================================
                // L
                // ============================================================

                ["LA"] = "LAO PEOPLE'S DEMOCRATIC REPUBLIC",
                ["LB"] = "LEBANON",
                ["LC"] = "SAINT LUCIA",
                ["LI"] = "LIECHTENSTEIN",
                ["LK"] = "SRI LANKA",
                ["LR"] = "LIBERIA",
                ["LS"] = "LESOTHO",
                ["LT"] = "LITHUANIA",
                ["LU"] = "LUXEMBOURG",
                ["LV"] = "LATVIA",
                ["LY"] = "LIBYA",


                // ============================================================
                // M
                // ============================================================

                ["MA"] = "MOROCCO",
                ["MC"] = "MONACO",
                ["MD"] = "MOLDOVA, REPUBLIC OF",
                ["ME"] = "MONTENEGRO",
                ["MF"] = "SAINT MARTIN (FRENCH PART)",
                ["MG"] = "MADAGASCAR",
                ["MH"] = "MARSHALL ISLANDS",
                ["MK"] = "NORTH MACEDONIA",
                ["ML"] = "MALI",
                ["MM"] = "MYANMAR",
                ["MN"] = "MONGOLIA",
                ["MO"] = "MACAO",
                ["MP"] = "NORTHERN MARIANA ISLANDS",
                ["MQ"] = "MARTINIQUE",
                ["MR"] = "MAURITANIA",
                ["MS"] = "MONTSERRAT",
                ["MT"] = "MALTA",
                ["MU"] = "MAURITIUS",
                ["MV"] = "MALDIVES",
                ["MW"] = "MALAWI",
                ["MX"] = "MEXICO",
                ["MY"] = "MALAYSIA",
                ["MZ"] = "MOZAMBIQUE",

                // ============================================================
                // N
                // ============================================================

                ["NA"] = "NAMIBIA",
                ["NC"] = "NEW CALEDONIA",
                ["NE"] = "NIGER",
                ["NF"] = "NORFOLK ISLAND",
                ["NG"] = "NIGERIA",
                ["NI"] = "NICARAGUA",
                ["NL"] = "NETHERLANDS",
                ["NO"] = "NORWAY",
                ["NP"] = "NEPAL",
                ["NR"] = "NAURU",
                ["NU"] = "NIUE",
                ["NZ"] = "NEW ZEALAND",


                // ============================================================
                // O
                // ============================================================

                ["OM"] = "OMAN",


                // ============================================================
                // P
                // ============================================================

                ["PA"] = "PANAMA",
                ["PE"] = "PERU",
                ["PF"] = "FRENCH POLYNESIA",
                ["PG"] = "PAPUA NEW GUINEA",
                ["PH"] = "PHILIPPINES",
                ["PK"] = "PAKISTAN",
                ["PL"] = "POLAND",
                ["PM"] = "SAINT PIERRE AND MIQUELON",
                ["PN"] = "PITCAIRN",
                ["PR"] = "PUERTO RICO",
                ["PS"] = "PALESTINE, STATE OF",
                ["PT"] = "PORTUGAL",
                ["PW"] = "PALAU",
                ["PY"] = "PARAGUAY",


                // ============================================================
                // Q
                // ============================================================

                ["QA"] = "QATAR",


                // ============================================================
                // R
                // ============================================================

                ["RE"] = "RÉUNION",
                ["RO"] = "ROMANIA",
                ["RS"] = "SERBIA",
                ["RU"] = "RUSSIAN FEDERATION",
                ["RW"] = "RWANDA",


                // ============================================================
                // S
                // ============================================================

                ["SA"] = "SAUDI ARABIA",
                ["SB"] = "SOLOMON ISLANDS",
                ["SC"] = "SEYCHELLES",
                ["SD"] = "SUDAN",
                ["SE"] = "SWEDEN",
                ["SG"] = "SINGAPORE",
                ["SH"] = "SAINT HELENA, ASCENSION AND TRISTAN DA CUNHA",
                ["SI"] = "SLOVENIA",
                ["SJ"] = "SVALBARD AND JAN MAYEN",
                ["SK"] = "SLOVAKIA",
                ["SL"] = "SIERRA LEONE",
                ["SM"] = "SAN MARINO",
                ["SN"] = "SENEGAL",
                ["SO"] = "SOMALIA",
                ["SR"] = "SURINAME",
                ["SS"] = "SOUTH SUDAN",
                ["ST"] = "SAO TOME AND PRINCIPE",
                ["SV"] = "EL SALVADOR",
                ["SX"] = "SINT MAARTEN (DUTCH PART)",
                ["SY"] = "SYRIAN ARAB REPUBLIC",
                ["SZ"] = "ESWATINI",

                // ============================================================
                // T
                // ============================================================

                ["TC"] = "TURKS AND CAICOS ISLANDS",
                ["TD"] = "CHAD",
                ["TF"] = "FRENCH SOUTHERN TERRITORIES",
                ["TG"] = "TOGO",
                ["TH"] = "THAILAND",
                ["TJ"] = "TAJIKISTAN",
                ["TK"] = "TOKELAU",
                ["TL"] = "TIMOR-LESTE",
                ["TM"] = "TURKMENISTAN",
                ["TN"] = "TUNISIA",
                ["TO"] = "TONGA",
                ["TR"] = "TURKIYE",
                ["TT"] = "TRINIDAD AND TOBAGO",
                ["TV"] = "TUVALU",
                ["TW"] = "TAIWAN, PROVINCE OF CHINA",
                ["TZ"] = "TANZANIA, UNITED REPUBLIC OF",


                // ============================================================
                // U
                // ============================================================

                ["UA"] = "UKRAINE",
                ["UG"] = "UGANDA",
                ["UM"] = "UNITED STATES MINOR OUTLYING ISLANDS",
                ["US"] = "UNITED STATES OF AMERICA",
                ["UY"] = "URUGUAY",
                ["UZ"] = "UZBEKISTAN",


                // ============================================================
                // V
                // ============================================================

                ["VA"] = "HOLY SEE",
                ["VC"] = "SAINT VINCENT AND THE GRENADINES",
                ["VE"] = "VENEZUELA, BOLIVARIAN REPUBLIC OF",
                ["VG"] = "VIRGIN ISLANDS, BRITISH",
                ["VI"] = "VIRGIN ISLANDS, U.S.",
                ["VN"] = "VIET NAM",
                ["VU"] = "VANUATU",


                // ============================================================
                // W
                // ============================================================

                ["WF"] = "WALLIS AND FUTUNA",
                ["WS"] = "SAMOA",


                // ============================================================
                // Y
                // ============================================================

                ["YE"] = "YEMEN",
                ["YT"] = "MAYOTTE",


                // ============================================================
                // Z
                // ============================================================

                ["ZA"] = "SOUTH AFRICA",
                ["ZM"] = "ZAMBIA",
                ["ZW"] = "ZIMBABWE"

            };


    }
}
