using System.Linq;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IrregularVerbs.Infrastructure.Persistence.DBContext.Migrations
{
    /// <summary>
    /// Carga inicial del catálogo de verbos (E02-HU09). EF la aplica una sola vez: después no se edita; una corrección es otra
    /// migración que hace <c>UPDATE</c> del verbo sin cambiar su <c>Id</c>.
    /// </summary>
    public partial class CargaInicialCatalogoVerbos : Migration
    {
        // Infinitivo, pasado simple, participio y traducciones. En una forma, «a+b» son dos palabras obligatorias y «a/b» dos
        // alternativas. La primera traducción es la principal.
        private static readonly (string Infinitivo, string PasadoSimple, string Participio, string[] Traducciones)[] Verbos =
        [
            ("arise", "arose", "arisen", ["aixecar-se el sol", "salir el sol"]),
            ("awake", "awoke", "awoken", ["despertar-se", "despertarse"]),
            ("be", "was+were", "been", ["ser", "estar", "ser o estar"]),
            ("bear", "bore", "born", ["naixer", "carregar", "nacer", "cargar"]),
            ("beat", "beat", "beaten", ["pegar"]),
            ("become", "became", "become", ["arribar a ser", "llegar a ser"]),
            ("begin", "began", "begun", ["començar", "comenzar"]),
            ("bend", "bent", "bent", ["doblegar", "doblar"]),
            ("bet", "bet", "bet", ["apostar"]),
            ("bind", "bound", "bound", ["lligar", "atar"]),
            ("bite", "bit", "bitten", ["mossegar", "morder"]),
            ("bleed", "bled", "bled", ["sagnar", "sangrar"]),
            ("blow", "blew", "blown", ["bufar", "soplar"]),
            ("break", "broke", "broken", ["trencar", "romper"]),
            ("bring", "brought", "brought", ["portar", "traer"]),
            ("build", "built", "built", ["construir"]),
            ("burst", "burst", "burst", ["rebentar", "reventar"]),
            ("burn", "burnt/burned", "burnt/burned", ["cremar", "quemar"]),
            ("buy", "bought", "bought", ["comprar"]),
            ("catch", "caught", "caught", ["atrapar"]),
            ("choose", "chose", "chosen", ["escollir", "escoger"]),
            ("come", "came", "come", ["venir"]),
            ("cost", "cost", "cost", ["costar"]),
            ("creep", "crept", "crept", ["arrossegar-se", "arrastrarse"]),
            ("cut", "cut", "cut", ["tallar", "cortar"]),
            ("deal", "dealt", "dealt", ["tractar", "tratar"]),
            ("dig", "dug", "dug", ["cavar"]),
            ("do", "did", "done", ["fer", "hacer"]),
            ("draw", "drew", "drawn", ["dibuixar", "dibujar"]),
            ("dream", "dreamt", "dreamt", ["somiar", "soñar"]),
            ("drink", "drank", "drunk", ["beure", "beber"]),
            ("drive", "drove", "driven", ["conduir", "conducir"]),
            ("eat", "ate", "eaten", ["menjar", "comer"]),
            ("fall", "fell", "fallen", ["caure", "caer"]),
            ("feed", "fed", "fed", ["alimentar"]),
            ("feel", "felt", "felt", ["sentir"]),
            ("fight", "fought", "fought", ["lluitar", "luchar"]),
            ("find", "found", "found", ["trobar", "encontrar"]),
            ("fly", "flew", "flown", ["volar"]),
            ("forbid", "forbade", "forbidden", ["prohibir"]),
            ("forecast", "forecast", "forecast", ["pronosticar"]),
            ("forget", "forgot", "forgotten", ["oblidar", "olvidar"]),
            ("forgive", "forgave", "forgiven", ["perdonar"]),
            ("freeze", "froze", "frozen", ["congelar"]),
            ("get", "got", "got", ["aconseguir", "conseguir"]),
            ("give", "gave", "given", ["donar", "dar"]),
            ("go", "went", "gone", ["anar", "ir"]),
            ("grow", "grew", "grown", ["créixer", "crecer"]),
            ("hang", "hung", "hung", ["penjar", "colgar"]),
            ("have", "had", "had", ["tenir", "tener"]),
            ("hear", "heard", "heard", ["sentir", "oír"]),
            ("hide", "hid", "hidden", ["amagar", "esconder"]),
            ("hit", "hit", "hit", ["pegar"]),
            ("hold", "held", "held", ["sostenir", "sostener"]),
            ("hurt", "hurt", "hurt", ["fer mal", "hacer daño"]),
            ("keep", "kept", "kept", ["guardar"]),
            ("kneel", "knelt", "knelt", ["agenollar-se", "arrodillarse"]),
            ("know", "knew", "known", ["saber"]),
            ("lay", "laid", "laid", ["estendre", "extender"]),
            ("lead", "led", "led", ["guiar"]),
            ("learn", "learnt/learned", "learnt/learned", ["aprendre", "aprender"]),
            ("leave", "left", "left", ["deixar", "dejar"]),
            ("lend", "lent", "lent", ["deixar prestat", "prestar"]),
            ("let", "let", "let", ["permetre", "permitir"]),
            ("lie", "lied", "lied", ["mentir"]),
            ("light", "lit", "lit", ["il·luminar", "iluminar"]),
            ("lose", "lost", "lost", ["perdre", "perder"]),
            ("make", "made", "made", ["fer", "hacer"]),
            ("mean", "meant", "meant", ["significar"]),
            ("meet", "met", "met", ["trobar-se", "encontrarse"]),
            ("mistake", "mistook", "mistaken", ["equivocar-se", "equivocarse"]),
            ("misunderstand", "misunderstood", "misunderstood", ["malentendre", "malentender"]),
            ("overtake", "overtook", "overtaken", ["avançar", "adelantar"]),
            ("pay", "paid", "paid", ["pagar"]),
            ("put", "put", "put", ["posar", "poner"]),
            ("read", "read", "read", ["llegir", "leer"]),
            ("ride", "rode", "ridden", ["muntar", "montar"]),
            ("ring", "rang", "rung", ["sonar"]),
            ("rise", "rose", "risen", ["augmentar", "aumentar"]),
            ("run", "ran", "run", ["córrer", "correr"]),
            ("say", "said", "said", ["dir", "decir"]),
            ("see", "saw", "seen", ["veure", "ver"]),
            ("sell", "sold", "sold", ["vendre", "vender"]),
            ("send", "sent", "sent", ["enviar"]),
            ("set", "set", "set", ["instal·lar", "instalar"]),
            ("sew", "sewed", "sewn", ["cosir", "coser"]),
            ("shake", "shook", "shaken", ["sacsejar", "sacudir"]),
            ("shine", "shone", "shone", ["brillar"]),
            ("shoot", "shot", "shot", ["disparar"]),
            ("show", "showed", "shown", ["mostrar"]),
            ("shut", "shut", "shut", ["tancar", "cerrar"]),
            ("sing", "sang", "sung", ["cantar"]),
            ("sink", "sank", "sunk", ["enfonsar-se", "hundirse"]),
            ("sit", "sat", "sat", ["asseure's", "sentarse"]),
            ("sleep", "slept", "slept", ["dormir"]),
            ("smell", "smelt", "smelt", ["olorar", "oler"]),
            ("speak", "spoke", "spoken", ["parlar", "hablar"]),
            ("spell", "spelt", "spelt", ["lletrejar", "deletrear"]),
            ("spend", "spent", "spent", ["gastar"]),
            ("spill", "spilt", "spilt", ["vessar", "derramar"]),
            ("spin", "spun", "spun", ["girar"]),
            ("spoil", "spoilt/spoiled", "spoilt/spoiled", ["malcriar"]),
            ("spread", "spread", "spread", ["estendre", "extender"]),
            ("spring", "sprang", "sprung", ["brollar", "brotar"]),
            ("spit", "spat", "spat", ["escopir", "escupir"]),
            ("stand", "stood", "stood", ["estar dret", "estar de pie"]),
            ("steal", "stole", "stolen", ["robar"]),
            ("stick", "stuck", "stuck", ["enganxar", "pegar"]),
            ("sting", "stung", "stung", ["picar"]),
            ("strike", "struck", "struck", ["copejar", "golpear"]),
            ("swear", "swore", "sworn", ["jurar"]),
            ("sweep", "swept", "swept", ["agranar", "barrer"]),
            ("swim", "swam", "swum", ["nadar"]),
            ("swing", "swung", "swung", ["balancejar-se", "balancearse"]),
            ("take", "took", "taken", ["agafar", "coger"]),
            ("teach", "taught", "taught", ["ensenyar", "enseñar"]),
            ("tear", "tore", "torn", ["estripar", "rasgar"]),
            ("tell", "told", "told", ["explicar", "contar"]),
            ("think", "thought", "thought", ["pensar"]),
            ("throw", "threw", "thrown", ["llançar", "lanzar"]),
            ("understand", "understood", "understood", ["comprendre", "comprender"]),
            ("wake", "woke", "woken", ["despertar-se", "despertarse"]),
            ("wear", "wore", "worn", ["vestir"]),
            ("weep", "wept", "wept", ["plorar", "llorar"]),
            ("wet", "wet", "wet", ["mullar", "mojar"]),
            ("win", "won", "won", ["guanyar", "ganar"]),
            ("write", "wrote", "written", ["escriure", "escribir"]),
        ];

        // Imagen de cada verbo en wwwroot/imagenes/verbos; el que no está no tiene. El nombre es un identificador al azar: la
        // URL de la imagen no puede revelar el verbo que se pregunta en la práctica y en la prueba.
        private static readonly System.Collections.Generic.Dictionary<string, string> Imagenes = new()
        {
            ["arise"] = "eab50f96200b4ac89439f016e3b0177e.png",
            ["awake"] = "25cf6cece11b4f60bbacc73943da2ee2.png",
            ["be"] = "bd73649a393e4b25b0f0902c2092b573.png",
            ["bear"] = "dc98e825ae844379af2a712a39a7b366.png",
            ["beat"] = "3d6d4e82ae2146beaf6dac5b36be36c1.png",
            ["become"] = "6fd2830770e24fbc8166ad18514dcea7.png",
            ["begin"] = "ddedec32749848ff961bad7716d7ada6.png",
            ["bend"] = "aaa599a67e3f4c21aee8ccf86303282c.png",
            ["bet"] = "6e1c727eb35147f19969e14c6ecf1fb5.png",
            ["bind"] = "831ced2d4cdd45d59a6a1bef91001875.png",
            ["bite"] = "b6970bc707b84522ad23c565386bc473.png",
            ["bleed"] = "c68624d6a33b4d2c97508234a979d316.png",
            ["blow"] = "ae96f2a959264b81839709b64890b6c6.png",
            ["break"] = "d4cfb2d25ae24f739e734aeec2b25ca0.png",
            ["bring"] = "022f25c2fd604a88b10c54bec41cc988.png",
            ["build"] = "22d98bd2b70f41aebfa8224a7469ae91.png",
            ["burn"] = "c7914211edb14bc68bee3365aad7c440.png",
            ["burst"] = "5722058ad0314d2683f294697d9312b6.png",
            ["buy"] = "1034b71a01a7494eae8be45e117c451e.png",
            ["catch"] = "e59c581770654f22866e1abae28eac90.png",
            ["choose"] = "2cc79538012e42a2ab81ac6665bf2436.png",
            ["come"] = "64feb3d238db471fa8d16619ffd8580c.png",
            ["cost"] = "aedda036ecab4719ad811d5fed193bd2.png",
            ["creep"] = "704a51b64bf742efbf80bb7460f21c34.png",
            ["cut"] = "6003e89bdc25492dae4c9a130a920a0e.png",
            ["deal"] = "fd88b0f85ff4455598baec748bbbb151.png",
            ["dig"] = "77f9cf2a35cb468c906dcf48c615e8ae.png",
            ["do"] = "4ee9e63f4f07416fa27c36a33d96dbe4.png",
            ["draw"] = "2ce5770f4622420ab0c148b2830be5a4.png",
            ["dream"] = "e8478d63ae7a4820bde4568efb75a0bf.png",
            ["drink"] = "f2f50d9ebbc240d2a2154c7bd5606686.png",
            ["drive"] = "abeeb4ad348a4ba684b5eef3793e8fc4.png",
            ["eat"] = "29fd18fd64074840a2738b6717077969.png",
            ["fall"] = "1eed3ab9dbdd4b77951e9c6780b08fd6.png",
            ["feed"] = "988fc05693724c0380fc7004f169a641.png",
            ["feel"] = "8afeb2fd219a42b6b965fc5370e554b0.png",
            ["fight"] = "341e16d7c9ca461088e261b1accad74f.png",
            ["find"] = "ab31d1c67c9a461386f26f19feddb6b0.png",
            ["fly"] = "8ad4da962de34ec2bf20d820060b887f.png",
            ["forbid"] = "2aa008ea312b46238a0769bc0bdd7c79.png",
            ["forecast"] = "75a039ac4ef94767b31a2b26545feb13.png",
            ["forget"] = "ceb26ff44fb047318135fb97fc006609.png",
            ["forgive"] = "cad1ac3374a740da9a55ab2171c3b6cb.png",
            ["freeze"] = "b46ceba626ab418ba2557a86a0baf535.png",
            ["get"] = "7ad6c6433a5c4dae98e922778b91694f.png",
            ["give"] = "659226b3c9414bda84da73edb4f3b730.png",
            ["go"] = "071078fd6511460393b2af925fd5bae3.png",
            ["grow"] = "2b78bde08b2b4360856b18f87cbe04ac.png",
            ["hang"] = "9416c4b4f784462db5244d4018671d32.png",
            ["have"] = "4405c42936d341feb9a89669d2f9b9c6.png",
            ["hear"] = "941ba566be204c9ab88c729d55dd2491.png",
            ["hide"] = "6ebca6fb38cd41cba54a5b58135ddb4a.png",
            ["hit"] = "74af038e1e36477f96d4cba3c5fcb2c9.png",
            ["hold"] = "8f010248c73342898d7a6469c1f592a2.png",
            ["hurt"] = "77765228657d48a1b28b6c044b1d91f0.png",
            ["keep"] = "be05e84c5df14235b93e9ee2a6839ed3.png",
            ["kneel"] = "7b876c8a2ccf49b1b4bb09297987c58a.png",
            ["know"] = "3615e7e53fb949d899c50856bb73e82c.png",
            ["lay"] = "ffd4ae88b3364b649624dd8677a06662.png",
            ["learn"] = "966a22eee7de4628b1e66688a101ea16.png",
            ["leave"] = "c00eb61eeb8f4039a9c0127f722aa1fe.png",
            ["lend"] = "11f56b44f9164b6493285e65c86a78ae.png",
            ["let"] = "2d262f50d6f349de9fa7d243fc4cca13.png",
            ["lie"] = "24a186507e11450588d2a4623faeae01.png",
            ["light"] = "a52a04b0f98441ad839b5472b53c5c5f.png",
            ["make"] = "b5fee46d707b4e968985275631099c6b.png",
            ["mean"] = "799c2069b7064eb3bcbacd4a5fe8b686.png",
            ["meet"] = "a70a6ed7edbd4d7a998aaeb023392813.png",
            ["mistake"] = "74e88e2a1a0c45eebefc28926792ff97.png",
            ["misunderstand"] = "214ad324ee0f47c0a627ba4882d8f0a1.png",
            ["pay"] = "95fe292b25784a8ea3ca2541f8f723b8.png",
            ["put"] = "fc1d16a937d34de495919482684ef696.png",
            ["read"] = "db3c5b2e532043e1bb3d805532665f99.png",
            ["ride"] = "69ef5794e96a4a7d9bba2e4399477192.png",
            ["ring"] = "b06e1618afda4a33b0dbac5265369bac.png",
            ["rise"] = "9b89ed44450e40b59872d29154851a05.png",
            ["run"] = "82bac845a07648748797d1961ef2bae7.png",
            ["say"] = "5369beb4d540499f86ef11d30c8a75f6.png",
            ["see"] = "76ef7059e534433a8174a8324c631ab7.png",
            ["sell"] = "4e3b05b9840a4864b1e5407ec5c0b721.png",
            ["send"] = "e39002331ca74f5ea538985fe8c0cfae.png",
            ["set"] = "aee49ededf8d439e8a6eb6b0b5371f29.png",
            ["sew"] = "1d83fed50f5c485f8ea437840f8e2db1.png",
            ["shake"] = "98b6f7099f8f4372b30f1b2a33d1d91b.png",
            ["shine"] = "191d0249c5f3451b930a582d22ab991f.png",
            ["shoot"] = "019569e485754631a667a8de7cb2e0b3.png",
            ["show"] = "a960101c65a943da99055d17fa582d9d.png",
            ["shut"] = "e37d4256d55545d1ba1d04f168c99bf8.png",
            ["sing"] = "bf15f396916d4fafb68e276dd66356bb.png",
            ["sink"] = "5ce76ce053974a7a8b81642ad5fc721b.png",
            ["sit"] = "b41da035878e448da056f4d5ea49bd95.png",
            ["sleep"] = "2ff8c0b6ee084f26b50729f3a33d350f.png",
            ["smell"] = "89aa5b06276e4e738c5cb31239926b9e.png",
            ["speak"] = "0877f6fdf4404df1bb7a1599f34d0c5b.png",
            ["spell"] = "81512b37a6d94c46addfffe4407c7c31.png",
            ["spend"] = "f5bdb16f5e8b4bc5a563733269a851eb.png",
            ["spill"] = "a5303508cf0345aface319a30529bb3b.png",
            ["spin"] = "b7f9d1b5d0954eecb6b83f741f5e5b26.png",
            ["spit"] = "c9936e284ea04d6e916060221b32fe40.png",
            ["spread"] = "73a4ab0360c148f19f258670ffa78098.png",
            ["spring"] = "5d8a11226cf442889b419f0eda77ef74.png",
            ["stand"] = "7d2fb386e7144042bf4baa8c8b589655.png",
            ["steal"] = "11616c8c92d942cf97ed63c346636bc8.png",
            ["stick"] = "66a54a76ee104b1789fe407c0c0c1290.png",
            ["sting"] = "f953b7e6d6244cf2a13beba8f83ccca1.png",
            ["strike"] = "b93687669e2d4bcc876705c1566c5507.png",
            ["swear"] = "cb1c65fa89b64eddaca418d7f0f2cd89.png",
            ["sweep"] = "0b584aee7d5c42d9a8bc79339aaa5862.png",
            ["swim"] = "88f8c5455c4d42599fdcce6cbc703047.png",
            ["swing"] = "3a62ee04a4e44aa19b4c97a24d879e6b.png",
            ["take"] = "caddbc4e75c84b3fadb3b9c39e34b1ef.png",
            ["teach"] = "725096b0ceca42899cccdabd123be073.png",
            ["tear"] = "2153f8621a58490ca468fa6d8dcac561.png",
            ["tell"] = "9871e10a13c14089b084db1785799e03.png",
            ["think"] = "091ef0da6d134ba2b61121ffe44cab37.png",
            ["throw"] = "e721ea57e9a2428dacb4dd34749df741.png",
            ["understand"] = "0cd88c2b9a3f498aaca0fed2b48d8bff.png",
            ["wake"] = "f64d743eb42545119ef86bb201778ba3.png",
            ["wear"] = "b0e5016b3f5d49b3964cae4d1b293cfe.png",
            ["weep"] = "aa21fd24d02040b7b5b31b00487bbcbc.png",
            ["wet"] = "421fb95286004470a070c34d51a3f6cc.png",
            ["win"] = "262579579dfd44b0a6d74aff67e30dc5.png",
            ["write"] = "264d176f9bfd4c6682b93317fecbc55b.png",
        };

        private const string Fecha = "TIMESTAMPTZ '2026-12-24 00:00:00+00'";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var verbo in Verbos)
            {
                string formas = string.Join(", ", Forma(1, verbo.Infinitivo), Forma(2, verbo.PasadoSimple), Forma(3, verbo.Participio));
                string traducciones = string.Join(", ", verbo.Traducciones.Select((texto, i) => $"({i}, {Literal(texto)}, {(i == 0 ? "TRUE" : "FALSE")})"));

                string imagen = Imagenes.TryGetValue(verbo.Infinitivo, out string fichero) ? Literal(fichero) : "NULL";

                // El ORDER BY hace que los id de las traducciones sigan el orden del listado.
                migrationBuilder.Sql($"""
                    WITH verbo AS (
                        INSERT INTO "Verbos" ("Activo", "Imagen", "FechaModificacion") VALUES (TRUE, {imagen}, {Fecha}) RETURNING "Id"
                    ), formas AS (
                        INSERT INTO "FormasVerbo" ("VerboId", "Forma", "Palabra1", "Palabra2", "Combinacion")
                        SELECT verbo."Id", f.forma, f.palabra1, f.palabra2, f.combinacion
                        FROM verbo, (VALUES {formas}) AS f (forma, palabra1, palabra2, combinacion)
                    )
                    INSERT INTO "TraduccionesVerbo" ("VerboId", "Texto", "EsPrincipal")
                    SELECT verbo."Id", t.texto, t.principal
                    FROM verbo, (VALUES {traducciones}) AS t (orden, texto, principal)
                    ORDER BY t.orden;
                    """);
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            string infinitivos = string.Join(", ", Verbos.Select(v => Literal(v.Infinitivo)));

            // Las formas y las traducciones se borran en cascada.
            migrationBuilder.Sql($"""
                DELETE FROM "Verbos" WHERE "Id" IN (
                    SELECT "VerboId" FROM "FormasVerbo" WHERE "Forma" = 1 AND "Palabra1" IN ({infinitivos}));
                """);
        }

        // Fila de VALUES de una forma: combinación 1 = una palabra, 2 = las dos, 3 = cualquiera.
        private static string Forma(int forma, string palabras)
        {
            string[] partes = palabras.Split('+', '/');
            int combinacion = palabras.Contains('+') ? 2 : palabras.Contains('/') ? 3 : 1;
            string segunda = partes.Length > 1 ? Literal(partes[1]) : "NULL::text";

            return $"({forma}::smallint, {Literal(partes[0])}, {segunda}, {combinacion}::smallint)";
        }

        private static string Literal(string texto) => $"'{texto.Replace("'", "''")}'";
    }
}
