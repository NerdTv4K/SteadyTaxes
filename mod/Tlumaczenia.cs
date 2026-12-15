using System;
using System.Collections.Generic;

namespace StalePodatki
{
    // Tłumaczenia na pozostałe języki gry (poza PL i EN, które są w kodzie przy Mod.T).
    // Klucz = tekst angielski z Mod.T; brak wpisu → zostaje angielski.
    // Kolejność: de, es, fr, ko, pt (brazylijski), ru, zh (uproszczony) – tak jak lista języków w grze.
    internal static class Tlumaczenia
    {
        private static readonly string[] Jezyki = { "de", "es", "fr", "ko", "pt", "ru", "zh" };
        private static Dictionary<string, string[]> slownik;

        internal static string Daj(string en, string jezyk)
        {
            try
            {
                int i = Array.IndexOf(Jezyki, jezyk);
                if (i < 0) return en;
                if (slownik == null) slownik = Zbuduj();
                return slownik.TryGetValue(en, out var t) && i < t.Length && !string.IsNullOrEmpty(t[i]) ? t[i] : en;
            }
            catch { return en; }
        }

        private static void D(Dictionary<string, string[]> d, string en, params string[] t) => d[en] = t;

        private static Dictionary<string, string[]> Zbuduj()
        {
            var d = new Dictionary<string, string[]>();
            D(d, "Taxes always at their full amount, as in a new city – the game no longer cuts them when you have a lot of money.",
                "Steuern immer in voller Höhe wie in einer neuen Stadt – das Spiel kürzt sie nicht mehr, wenn du viel Geld hast.",
                "Impuestos siempre completos, como en una ciudad nueva: el juego ya no los recorta cuando tienes mucho dinero.",
                "Des impôts toujours entiers, comme dans une nouvelle ville – le jeu ne les réduit plus quand vous avez beaucoup d'argent.",
                "세금을 항상 새 도시처럼 전액 받습니다 – 돈이 많아도 게임이 더 이상 세금을 깎지 않습니다.",
                "Impostos sempre no valor integral, como numa cidade nova – o jogo não os reduz mais quando você tem muito dinheiro.",
                "Налоги всегда в полном размере, как в новом городе – игра больше не урезает их, когда у вас много денег.",
                "税收始终为全额，与新城市一样——资金充裕时游戏不再削减税收。");
            D(d, "The more money and residents your city has, the more the game secretly cuts your tax income – down to 1%. This mod turns that off: you always get the full amount, as in a new city.",
                "Je mehr Geld und Einwohner deine Stadt hat, desto stärker kürzt das Spiel heimlich deine Steuereinnahmen – bis auf 1 %. Dieser Mod schaltet das ab: Du bekommst immer den vollen Betrag, wie in einer neuen Stadt.",
                "Cuanto más dinero y habitantes tiene tu ciudad, más recorta el juego en secreto tus ingresos por impuestos, hasta el 1 %. Este mod lo desactiva: siempre recibes el importe completo, como en una ciudad nueva.",
                "Plus votre ville a d'argent et d'habitants, plus le jeu réduit en secret vos recettes fiscales – jusqu'à 1 %. Ce mod désactive cela : vous recevez toujours le montant entier, comme dans une nouvelle ville.",
                "도시의 돈과 주민이 많을수록 게임이 몰래 세금 수입을 최대 1%까지 깎습니다. 이 모드는 그것을 끕니다: 새 도시처럼 항상 전액을 받습니다.",
                "Quanto mais dinheiro e moradores sua cidade tem, mais o jogo corta em segredo a receita de impostos – até 1%. Este mod desativa isso: você sempre recebe o valor integral, como numa cidade nova.",
                "Чем больше в городе денег и жителей, тем сильнее игра незаметно урезает налоговые доходы – вплоть до 1%. Этот мод это отключает: вы всегда получаете полную сумму, как в новом городе.",
                "城市的资金和居民越多，游戏就越会暗中削减税收——最低只剩 1%。本模组关闭这一机制：你始终获得全额税收，与新城市一样。");
            D(d, "• Your tax rates, fees and expenses stay unchanged.\n• There is a slider in the options: 100% = as in a new city, you can set less or more.\n• Rich, big cities may earn many times more than before.\n• If you turn the mod off, the game slowly goes back to its own calculation.",
                "• Deine Steuersätze, Gebühren und Ausgaben bleiben unverändert.\n• In den Optionen gibt es einen Schieberegler: 100 % = wie in einer neuen Stadt, weniger oder mehr ist möglich.\n• Reiche, große Städte können ein Vielfaches von vorher verdienen.\n• Schaltest du den Mod aus, kehrt das Spiel langsam zu seiner eigenen Berechnung zurück.",
                "• Tus tipos impositivos, tarifas y gastos no cambian.\n• En las opciones hay un control deslizante: 100 % = como en una ciudad nueva; puedes poner menos o más.\n• Las ciudades grandes y ricas pueden ganar muchas veces más que antes.\n• Si desactivas el mod, el juego vuelve poco a poco a su propio cálculo.",
                "• Vos taux d'imposition, redevances et dépenses restent inchangés.\n• Un curseur dans les options : 100 % = comme dans une nouvelle ville, vous pouvez mettre moins ou plus.\n• Les grandes villes riches peuvent gagner bien plus qu'avant.\n• Si vous désactivez le mod, le jeu revient peu à peu à son propre calcul.",
                "• 세율, 요금, 지출은 그대로입니다.\n• 옵션에 슬라이더가 있습니다: 100% = 새 도시와 같음, 더 낮거나 높게 설정할 수 있습니다.\n• 부유한 대도시는 이전보다 몇 배 더 벌 수 있습니다.\n• 모드를 끄면 게임이 서서히 자체 계산으로 돌아갑니다.",
                "• Suas alíquotas, taxas e despesas não mudam.\n• Há um controle deslizante nas opções: 100% = como numa cidade nova; você pode pôr menos ou mais.\n• Cidades grandes e ricas podem ganhar muitas vezes mais do que antes.\n• Se você desligar o mod, o jogo volta aos poucos ao próprio cálculo.",
                "• Ваши ставки налогов, сборы и расходы не меняются.\n• В настройках есть ползунок: 100% = как в новом городе, можно поставить меньше или больше.\n• Богатые большие города могут зарабатывать во много раз больше, чем раньше.\n• Если отключить мод, игра постепенно вернётся к своему расчёту.",
                "• 你的税率、收费和支出保持不变。\n• 选项中有滑块：100% = 与新城市一样，可调低或调高。\n• 富裕的大城市收入可能是以前的许多倍。\n• 关闭模组后，游戏会慢慢恢复自己的计算方式。");

            // Opcje.
            D(d, "Taxes", "Steuern", "Impuestos", "Impôts", "세금", "Impostos", "Налоги", "税收");
            D(d, "Tax income level", "Höhe der Steuereinnahmen", "Nivel de ingresos por impuestos", "Niveau des recettes fiscales", "세금 수입 수준", "Nível da receita de impostos", "Уровень налоговых доходов", "税收收入水平");
            D(d, "100% = the same as in a new city (default). Lower = harder, higher = easier. Applies to all zones at once and works right away, also during play. Your tax rates stay unchanged.",
                "100 % = wie in einer neuen Stadt (Standard). Weniger = schwerer, mehr = leichter. Gilt für alle Zonen zugleich und wirkt sofort, auch während des Spiels. Deine Steuersätze bleiben unverändert.",
                "100 % = igual que en una ciudad nueva (predeterminado). Menos = más difícil, más = más fácil. Se aplica a todas las zonas a la vez y funciona al instante, también durante la partida. Tus tipos impositivos no cambian.",
                "100 % = comme dans une nouvelle ville (par défaut). Moins = plus difficile, plus = plus facile. S'applique à toutes les zones à la fois et agit immédiatement, même en cours de partie. Vos taux d'imposition restent inchangés.",
                "100% = 새 도시와 같음(기본값). 낮추면 어려워지고 높이면 쉬워집니다. 모든 구역에 한꺼번에 적용되며 플레이 중에도 즉시 작동합니다. 세율은 그대로입니다.",
                "100% = igual a uma cidade nova (padrão). Menos = mais difícil, mais = mais fácil. Vale para todas as zonas de uma vez e funciona na hora, também durante o jogo. Suas alíquotas não mudam.",
                "100% = как в новом городе (по умолчанию). Меньше = сложнее, больше = легче. Действует сразу на все зоны и применяется мгновенно, в том числе во время игры. Ваши ставки налогов не меняются.",
                "100% = 与新城市相同（默认）。调低更难，调高更容易。同时作用于所有区域，游戏中也会立即生效。你的税率保持不变。");

            D(d, "What this mod does",
                "Was dieser Mod macht",
                "Qué hace este mod",
                "Ce que fait ce mod",
                "이 모드가 하는 일",
                "O que este mod faz",
                "Что делает этот мод",
                "本模组的作用");
            D(d, "Without the mod: the game has a hidden tax multiplier that it never shows you. The more money and residents you have, the lower it gets – down to 1% in a rich city. Tax rates still say e.g. 12%, but you receive only a small part of the money.",
                "Ohne den Mod: Das Spiel hat einen versteckten Steuermultiplikator, den es nie anzeigt. Je mehr Geld und Einwohner du hast, desto niedriger wird er – in einer reichen Stadt bis auf 1 %. Die Steuersätze zeigen weiter z. B. 12 %, aber du bekommst nur einen kleinen Teil des Geldes.",
                "Sin el mod: el juego tiene un multiplicador de impuestos oculto que nunca muestra. Cuanto más dinero y habitantes tienes, más baja: hasta el 1 % en una ciudad rica. Los tipos siguen mostrando, por ejemplo, el 12 %, pero solo recibes una pequeña parte del dinero.",
                "Sans le mod : le jeu a un multiplicateur d'impôts caché qu'il n'affiche jamais. Plus vous avez d'argent et d'habitants, plus il baisse – jusqu'à 1 % dans une ville riche. Les taux affichent toujours par exemple 12 %, mais vous ne recevez qu'une petite partie de l'argent.",
                "모드가 없을 때: 게임에는 절대 보여주지 않는 숨겨진 세금 배율이 있습니다. 돈과 주민이 많을수록 낮아지며, 부유한 도시에서는 1%까지 떨어집니다. 세율은 여전히 예를 들어 12%로 표시되지만 실제로는 돈의 일부만 받습니다.",
                "Sem o mod: o jogo tem um multiplicador de impostos oculto que nunca mostra. Quanto mais dinheiro e moradores você tem, mais ele cai – até 1% numa cidade rica. As alíquotas continuam mostrando, por exemplo, 12%, mas você recebe só uma pequena parte do dinheiro.",
                "Без мода: в игре есть скрытый множитель налогов, который она нигде не показывает. Чем больше у вас денег и жителей, тем он ниже – в богатом городе вплоть до 1%. Ставки по-прежнему показывают, например, 12%, но вы получаете лишь малую часть денег.",
                "不使用模组时：游戏有一个从不显示的隐藏税收倍率。资金和居民越多，倍率越低——富裕城市最低只有 1%。税率仍显示例如 12%，但你只能得到一小部分钱。");
            D(d, "With the mod: the multiplier stays at the level set above, no matter how rich or big the city is. It works for residential, commercial, industrial and office zones.",
                "Mit dem Mod: Der Multiplikator bleibt auf dem oben eingestellten Wert, egal wie reich oder groß die Stadt ist. Gilt für Wohn-, Gewerbe-, Industrie- und Bürogebiete.",
                "Con el mod: el multiplicador se queda en el nivel ajustado arriba, sin importar lo rica o grande que sea la ciudad. Funciona con zonas residenciales, comerciales, industriales y de oficinas.",
                "Avec le mod : le multiplicateur reste au niveau réglé ci-dessus, quelle que soit la richesse ou la taille de la ville. Cela vaut pour les zones résidentielles, commerciales, industrielles et de bureaux.",
                "모드 사용 시: 도시가 아무리 부유하고 커도 배율은 위에서 설정한 수준으로 유지됩니다. 주거, 상업, 산업, 사무 구역에 모두 적용됩니다.",
                "Com o mod: o multiplicador fica no nível definido acima, não importa quão rica ou grande seja a cidade. Vale para zonas residenciais, comerciais, industriais e de escritórios.",
                "С модом: множитель остаётся на уровне, заданном выше, каким бы богатым и большим ни был город. Действует на жилые, торговые, промышленные и офисные зоны.",
                "使用模组时：无论城市多富裕、多大，倍率都保持在上方设置的水平。适用于住宅、商业、工业和办公区。");
            D(d, "Tax rates, service fees, tickets, tuition and expenses are not changed. A small city that is losing money can get more than 100% from the game as hidden help – if you miss it, move the slider up. You can turn the mod off at any time; the game then slowly goes back to its own calculation.",
                "Steuersätze, Gebühren, Fahrkarten, Studiengebühren und Ausgaben bleiben unverändert. Eine kleine Stadt mit Verlust kann vom Spiel als versteckte Hilfe mehr als 100 % bekommen – fehlt sie dir, schiebe den Regler höher. Du kannst den Mod jederzeit ausschalten; das Spiel kehrt dann langsam zu seiner eigenen Berechnung zurück.",
                "Los tipos impositivos, tarifas, billetes, matrículas y gastos no cambian. Una ciudad pequeña con pérdidas puede recibir del juego más del 100 % como ayuda oculta; si la echas en falta, sube el control. Puedes desactivar el mod cuando quieras; el juego vuelve entonces poco a poco a su propio cálculo.",
                "Les taux d'imposition, redevances, billets, frais de scolarité et dépenses ne changent pas. Une petite ville en déficit peut recevoir du jeu plus de 100 % comme aide cachée – si elle vous manque, montez le curseur. Vous pouvez désactiver le mod à tout moment ; le jeu revient alors peu à peu à son propre calcul.",
                "세율, 요금, 승차권, 등록금, 지출은 그대로입니다. 적자인 작은 도시는 게임에서 숨겨진 지원으로 100% 넘게 받을 수 있습니다 – 필요하면 슬라이더를 올리세요. 모드는 언제든 끌 수 있으며, 그러면 게임이 서서히 자체 계산으로 돌아갑니다.",
                "Alíquotas, taxas, passagens, mensalidades e despesas não mudam. Uma cidade pequena no prejuízo pode receber do jogo mais de 100% como ajuda oculta – se sentir falta, suba o controle. Você pode desligar o mod quando quiser; o jogo então volta aos poucos ao próprio cálculo.",
                "Ставки налогов, сборы, билеты, плата за обучение и расходы не меняются. Небольшой убыточный город может получать от игры больше 100% как скрытую помощь – если её не хватает, поднимите ползунок. Мод можно отключить в любой момент; тогда игра постепенно вернётся к своему расчёту.",
                "税率、收费、车票、学费和支出都不变。亏损的小城市可能从游戏得到超过 100% 的隐藏补助——如果需要，请调高滑块。你可以随时关闭模组，游戏会慢慢恢复自己的计算方式。");

            // Wspólne okno powitalne (TekstyOkna).
            D(d, "Welcome to {0}!", "Willkommen bei {0}!", "¡Bienvenido a {0}!", "Bienvenue dans {0} !", "{0}에 오신 것을 환영합니다!", "Bem-vindo ao {0}!", "Добро пожаловать в {0}!", "欢迎使用 {0}！");
            D(d, "{0} – updated to {1}", "{0} – aktualisiert auf {1}", "{0}: actualizado a {1}", "{0} – mis à jour en {1}", "{0} – {1}(으)로 업데이트됨", "{0} – atualizado para {1}", "{0} – обновлено до {1}", "{0} 已更新到 {1}");
            D(d, "Welcome to NerdTV mods!", "Willkommen bei den NerdTV-Mods!", "¡Bienvenido a los mods de NerdTV!", "Bienvenue dans les mods NerdTV !", "NerdTV 모드에 오신 것을 환영합니다!", "Bem-vindo aos mods da NerdTV!", "Добро пожаловать в моды NerdTV!", "欢迎使用 NerdTV 模组！");
            D(d, "NerdTV mods – what's new", "NerdTV-Mods – was ist neu", "Mods de NerdTV: novedades", "Mods NerdTV – nouveautés", "NerdTV 모드 – 새로운 점", "Mods da NerdTV – novidades", "Моды NerdTV – что нового", "NerdTV 模组——更新内容");
            D(d, "What's new:", "Neu:", "Novedades:", "Nouveautés :", "새로운 점:", "Novidades:", "Что нового:", "更新内容：");
            D(d, "New", "Neu", "Nuevo", "Nouveau", "신규", "Novo", "Новый", "新");
            D(d, "Remind me later", "Später erinnern", "Recordármelo más tarde", "Me le rappeler plus tard", "나중에 알림", "Lembrar depois", "Напомнить позже", "稍后提醒");
            D(d, "Don't show again", "Nicht mehr anzeigen", "No volver a mostrar", "Ne plus afficher", "다시 보지 않기", "Não mostrar novamente", "Больше не показывать", "不再显示");
            return d;
        }
    }
}
