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

        // Cada verbo lleva la imagen «infinitivo.png» de wwwroot/imagenes/verbos, menos estos.
        private static readonly string[] SinImagen = ["lead", "lose", "overtake", "spoil"];

        private const string Fecha = "TIMESTAMPTZ '2026-12-24 00:00:00+00'";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var verbo in Verbos)
            {
                string formas = string.Join(", ", Forma(1, verbo.Infinitivo), Forma(2, verbo.PasadoSimple), Forma(3, verbo.Participio));
                string traducciones = string.Join(", ", verbo.Traducciones.Select((texto, i) => $"({i}, {Literal(texto)}, {(i == 0 ? "TRUE" : "FALSE")})"));

                string imagen = SinImagen.Contains(verbo.Infinitivo) ? "NULL" : Literal(verbo.Infinitivo + ".png");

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
