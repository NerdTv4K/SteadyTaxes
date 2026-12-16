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
            D(d, "• Your fees and expenses stay unchanged, and tax rates change only if you want them to.\n• There is a slider in the options: 100% = as in a new city, you can set less or more.\n• Rich, big cities may earn many times more than before.\n• If you turn the mod off, the game slowly goes back to its own calculation.",
                "• Deine Gebühren und Ausgaben bleiben unverändert, Steuersätze ändern sich nur, wenn du es willst.\n• In den Optionen gibt es einen Schieberegler: 100 % = wie in einer neuen Stadt, weniger oder mehr ist möglich.\n• Reiche, große Städte können ein Vielfaches von vorher verdienen.\n• Schaltest du den Mod aus, kehrt das Spiel langsam zu seiner eigenen Berechnung zurück.",
                "• Tus tarifas y gastos no cambian, y los tipos impositivos solo si tú quieres.\n• En las opciones hay un control deslizante: 100 % = como en una ciudad nueva; puedes poner menos o más.\n• Las ciudades grandes y ricas pueden ganar muchas veces más que antes.\n• Si desactivas el mod, el juego vuelve poco a poco a su propio cálculo.",
                "• Vos redevances et dépenses restent inchangées, et les taux d'imposition ne changent que si vous le voulez.\n• Un curseur dans les options : 100 % = comme dans une nouvelle ville, vous pouvez mettre moins ou plus.\n• Les grandes villes riches peuvent gagner bien plus qu'avant.\n• Si vous désactivez le mod, le jeu revient peu à peu à son propre calcul.",
                "• 요금과 지출은 그대로이며, 세율은 원할 때만 바뀝니다.\n• 옵션에 슬라이더가 있습니다: 100% = 새 도시와 같음, 더 낮거나 높게 설정할 수 있습니다.\n• 부유한 대도시는 이전보다 몇 배 더 벌 수 있습니다.\n• 모드를 끄면 게임이 서서히 자체 계산으로 돌아갑니다.",
                "• Suas taxas e despesas não mudam, e as alíquotas só mudam se você quiser.\n• Há um controle deslizante nas opções: 100% = como numa cidade nova; você pode pôr menos ou mais.\n• Cidades grandes e ricas podem ganhar muitas vezes mais do que antes.\n• Se você desligar o mod, o jogo volta aos poucos ao próprio cálculo.",
                "• Ваши сборы и расходы не меняются, а ставки налогов – только если вы сами захотите.\n• В настройках есть ползунок: 100% = как в новом городе, можно поставить меньше или больше.\n• Богатые большие города могут зарабатывать во много раз больше, чем раньше.\n• Если отключить мод, игра постепенно вернётся к своему расчёту.",
                "• 你的收费和支出保持不变，税率只在你需要时才改变。\n• 选项中有滑块：100% = 与新城市一样，可调低或调高。\n• 富裕的大城市收入可能是以前的许多倍。\n• 关闭模组后，游戏会慢慢恢复自己的计算方式。");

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
            D(d, "Service fees, tickets, tuition and expenses are not changed. A small city that is losing money can get more than 100% from the game as hidden help – if you miss it, move the slider up. You can turn the mod off at any time; the game then slowly goes back to its own calculation.",
                "Gebühren, Fahrkarten, Studiengebühren und Ausgaben bleiben unverändert. Eine kleine Stadt mit Verlust kann vom Spiel als versteckte Hilfe mehr als 100 % bekommen – fehlt sie dir, schiebe den Regler höher. Du kannst den Mod jederzeit ausschalten; das Spiel kehrt dann langsam zu seiner eigenen Berechnung zurück.",
                "Las tarifas, billetes, matrículas y gastos no cambian. Una ciudad pequeña con pérdidas puede recibir del juego más del 100 % como ayuda oculta; si la echas en falta, sube el control. Puedes desactivar el mod cuando quieras; el juego vuelve entonces poco a poco a su propio cálculo.",
                "Les redevances, billets, frais de scolarité et dépenses ne changent pas. Une petite ville en déficit peut recevoir du jeu plus de 100 % comme aide cachée – si elle vous manque, montez le curseur. Vous pouvez désactiver le mod à tout moment ; le jeu revient alors peu à peu à son propre calcul.",
                "요금, 승차권, 등록금, 지출은 그대로입니다. 적자인 작은 도시는 게임에서 숨겨진 지원으로 100% 넘게 받을 수 있습니다 – 필요하면 슬라이더를 올리세요. 모드는 언제든 끌 수 있으며, 그러면 게임이 서서히 자체 계산으로 돌아갑니다.",
                "Taxas, passagens, mensalidades e despesas não mudam. Uma cidade pequena no prejuízo pode receber do jogo mais de 100% como ajuda oculta – se sentir falta, suba o controle. Você pode desligar o mod quando quiser; o jogo então volta aos poucos ao próprio cálculo.",
                "Сборы, билеты, плата за обучение и расходы не меняются. Небольшой убыточный город может получать от игры больше 100% как скрытую помощь – если её не хватает, поднимите ползунок. Мод можно отключить в любой момент; тогда игра постепенно вернётся к своему расчёту.",
                "收费、车票、学费和支出都不变。亏损的小城市可能从游戏得到超过 100% 的隐藏补助——如果需要，请调高滑块。你可以随时关闭模组，游戏会慢慢恢复自己的计算方式。");

            // Wspólne okno powitalne (TekstyOkna).
            D(d, "Welcome to {0}!", "Willkommen bei {0}!", "¡Bienvenido a {0}!", "Bienvenue dans {0} !", "{0}에 오신 것을 환영합니다!", "Bem-vindo ao {0}!", "Добро пожаловать в {0}!", "欢迎使用 {0}！");
            D(d, "{0} – updated to {1}", "{0} – aktualisiert auf {1}", "{0}: actualizado a {1}", "{0} – mis à jour en {1}", "{0} – {1}(으)로 업데이트됨", "{0} – atualizado para {1}", "{0} – обновлено до {1}", "{0} 已更新到 {1}");
            D(d, "Welcome to NerdTV mods!", "Willkommen bei den NerdTV-Mods!", "¡Bienvenido a los mods de NerdTV!", "Bienvenue dans les mods NerdTV !", "NerdTV 모드에 오신 것을 환영합니다!", "Bem-vindo aos mods da NerdTV!", "Добро пожаловать в моды NerdTV!", "欢迎使用 NerdTV 模组！");
            D(d, "NerdTV mods – what's new", "NerdTV-Mods – was ist neu", "Mods de NerdTV: novedades", "Mods NerdTV – nouveautés", "NerdTV 모드 – 새로운 점", "Mods da NerdTV – novidades", "Моды NerdTV – что нового", "NerdTV 模组——更新内容");
            D(d, "What's new:", "Neu:", "Novedades:", "Nouveautés :", "새로운 점:", "Novidades:", "Что нового:", "更新内容：");
            D(d, "New", "Neu", "Nuevo", "Nouveau", "신규", "Novo", "Новый", "新");
            D(d, "Remind me later", "Später erinnern", "Recordármelo más tarde", "Me le rappeler plus tard", "나중에 알림", "Lembrar depois", "Напомнить позже", "稍后提醒");
            D(d, "Don't show again", "Nicht mehr anzeigen", "No volver a mostrar", "Ne plus afficher", "다시 보지 않기", "Não mostrar novamente", "Больше не показывать", "不再显示");

            // 1.1.0
            D(d, "Homes", "Wohnhäuser", "Viviendas", "Logements", "주택", "Casas", "Жильё", "住宅");
            D(d, "Shops", "Geschäfte", "Comercios", "Commerces", "상점", "Lojas", "Магазины", "商店");
            D(d, "Industry", "Industrie", "Industria", "Industrie", "산업", "Indústria", "Промышленность", "工业");
            D(d, "Offices", "Büros", "Oficinas", "Bureaux", "사무실", "Escritórios", "Офисы", "办公");
            D(d, "Income from each zone", "Einnahmen aus jeder Zone", "Ingresos de cada zona", "Recettes de chaque zone", "구역별 수입", "Receita de cada zona", "Доходы от каждой зоны", "各区域收入");
            D(d, "100% = unchanged. This only changes how much money you get, not the tax rate, so nobody complains. It works together with the slider at the top: 100% there and 50% here gives half.", "100 % = unverändert. Das ändert nur, wie viel Geld du bekommst, nicht den Steuersatz, also beschwert sich niemand. Wirkt zusammen mit dem Regler ganz oben: dort 100 % und hier 50 % ergibt die Hälfte.", "100 % = sin cambios. Solo cambia cuánto dinero recibes, no el tipo impositivo, así que nadie se queja. Funciona junto con el control de arriba: 100 % allí y 50 % aquí da la mitad.", "100 % = inchangé. Cela ne change que l’argent que vous recevez, pas le taux d’imposition, donc personne ne se plaint. S’ajoute au curseur du haut : 100 % là-haut et 50 % ici donnent la moitié.", "100% = 변경 없음. 받는 돈만 바뀌고 세율은 바뀌지 않으므로 아무도 불평하지 않습니다. 맨 위 슬라이더와 함께 적용됩니다: 위가 100%, 여기가 50%이면 절반을 받습니다.", "100% = sem mudança. Isto só muda quanto dinheiro você recebe, não a alíquota, então ninguém reclama. Funciona junto com o controle do topo: 100% lá e 50% aqui dá a metade.", "100% = без изменений. Меняется только сумма, которую вы получаете, а не ставка, поэтому никто не жалуется. Действует вместе с верхним ползунком: там 100%, а здесь 50% – получится половина.", "100% = 不变。这只改变你得到的钱，不改变税率，因此没有人会抱怨。它与最上方的滑块共同生效：上方 100%、此处 50%，就得到一半。");
            D(d, "Separate rates for poor and rich homes, and for small and big firms, are set in the game: Economy → Taxes.", "Eigene Sätze für arme und reiche Häuser sowie kleine und große Firmen stellst du im Spiel ein: Wirtschaft → Steuern.", "Los tipos separados para viviendas pobres y ricas, y para empresas pequeñas y grandes, se ajustan en el juego: Economía → Impuestos.", "Les taux séparés pour les logements pauvres et riches, et pour les petites et grandes entreprises, se règlent dans le jeu : Économie → Impôts.", "가난한 주택과 부유한 주택, 작은 회사와 큰 회사의 세율은 게임의 경제 → 세금에서 따로 정합니다.", "As alíquotas separadas para casas pobres e ricas, e para empresas pequenas e grandes, ficam no jogo: Economia → Impostos.", "Отдельные ставки для бедного и богатого жилья, для малых и крупных фирм задаются в игре: Экономика → Налоги.", "贫富住宅和大小公司的单独税率在游戏中设置：经济 → 税收。");
            D(d, "The slider under the picture sets all levels at once. Red number: the tax is too high and buildings will complain.", "Der Regler unter dem Bild stellt alle Stufen zugleich ein. Rote Zahl: Die Steuer ist zu hoch, Gebäude werden sich beschweren.", "El control bajo la imagen ajusta todos los niveles a la vez. Número rojo: el impuesto es demasiado alto y los edificios se quejarán.", "Le curseur sous l’image règle tous les niveaux à la fois. Nombre rouge : impôt trop élevé, les bâtiments vont se plaindre.", "그림 아래 슬라이더는 모든 레벨을 한꺼번에 정합니다. 빨간 숫자: 세금이 너무 높아 건물이 불평합니다.", "O controle sob a imagem ajusta todos os níveis de uma vez. Número vermelho: imposto alto demais, os edifícios vão reclamar.", "Ползунок под картинкой задаёт все уровни сразу. Красное число: налог слишком высок, здания будут жаловаться.", "图片下方的滑块同时设置所有级别。红色数字：税率过高，建筑会抱怨。");
            D(d, "All levels", "Alle Stufen", "Todos los niveles", "Tous les niveaux", "모든 레벨", "Todos os níveis", "Все уровни", "所有级别");
            D(d, "From {0}% buildings of this level complain about taxes", "Ab {0} % beschweren sich Gebäude dieser Stufe über Steuern", "Desde el {0} % los edificios de este nivel se quejan de los impuestos", "À partir de {0} %, les bâtiments de ce niveau se plaignent des impôts", "{0}%부터 이 레벨의 건물이 세금에 불평합니다", "A partir de {0}% os edifícios deste nível reclamam dos impostos", "Начиная с {0}% здания этого уровня жалуются на налоги", "从 {0}% 起，该级别的建筑会抱怨税收");
            D(d, "Level {0}: {1}", "Stufe {0}: {1}", "Nivel {0}: {1}", "Niveau {0} : {1}", "레벨 {0}: {1}", "Nível {0}: {1}", "Уровень {0}: {1}", "{0} 级：{1}");
            D(d, "poor", "arm", "pobres", "pauvres", "가난", "pobres", "бедные", "贫穷");
            D(d, "middle class", "mittel", "clase media", "classe moyenne", "중산층", "classe média", "средние", "中产");
            D(d, "rich", "reich", "ricos", "riches", "부유", "ricos", "богатые", "富裕");
            D(d, "small firms", "kleine Firmen", "empresas pequeñas", "petites entreprises", "작은 회사", "empresas pequenas", "малые фирмы", "小公司");
            D(d, "medium firms", "mittlere Firmen", "empresas medianas", "entreprises moyennes", "중간 회사", "empresas médias", "средние фирмы", "中型公司");
            D(d, "big firms", "große Firmen", "empresas grandes", "grandes entreprises", "큰 회사", "empresas grandes", "крупные фирмы", "大公司");
            D(d, "+ tourism, leisure, organic", "+ Tourismus, Freizeit, Bio", "+ turismo, ocio, ecológico", "+ tourisme, loisirs, bio", "+ 관광, 여가, 유기농", "+ turismo, lazer, orgânico", "+ туризм, отдых, эко", "+ 旅游、休闲、有机");
            D(d, "This slider also sets the tax for tourism, leisure and organic shops. The game itself gives you no way to change it.", "Dieser Regler legt auch die Steuer für Tourismus-, Freizeit- und Bio-Geschäfte fest. Im Spiel selbst lässt sie sich nicht ändern.", "Este control también fija el impuesto de los comercios de turismo, ocio y ecológicos. El juego no permite cambiarlo.", "Ce curseur fixe aussi l’impôt des commerces de tourisme, de loisirs et bio. Le jeu ne permet pas de le modifier.", "이 슬라이더는 관광, 여가, 유기농 상점의 세금도 정합니다. 게임 자체에서는 바꿀 수 없습니다.", "Este controle também define o imposto das lojas de turismo, lazer e orgânicas. O próprio jogo não permite mudá-lo.", "Этот ползунок задаёт и налог для магазинов туризма, отдыха и эко. Сама игра не даёт его изменить.", "此滑块也设置旅游、休闲和有机商店的税率。游戏本身无法更改它。");
            D(d, "• New in the Economy → Taxes window: separate tax sliders for each building level, so you can tax poor and rich homes or small and big firms differently.\n• A red number shows that the tax is too high and buildings will complain.\n• New in the options: a separate income slider for homes, shops, industry and offices.\n• The tax for tourism, leisure and organic shops can be changed too: use the level 1 slider of low density commercial.\n• Nothing changes in your city until you move a slider.", "• Neu im Fenster Wirtschaft → Steuern: eigene Steuerregler für jede Gebäudestufe, so kannst du arme und reiche Häuser oder kleine und große Firmen unterschiedlich besteuern.\n• Eine rote Zahl zeigt, dass die Steuer zu hoch ist und Gebäude sich beschweren werden.\n• Neu in den Optionen: ein eigener Einnahmenregler für Wohnhäuser, Geschäfte, Industrie und Büros.\n• Auch die Steuer für Tourismus-, Freizeit- und Bio-Geschäfte lässt sich ändern: mit dem Regler für Stufe 1 bei Gewerbe mit geringer Dichte.\n• In deiner Stadt ändert sich nichts, bis du einen Regler bewegst.", "• Nuevo en la ventana Economía → Impuestos: controles separados para cada nivel de edificio; así puedes cobrar distinto a viviendas pobres y ricas o a empresas pequeñas y grandes.\n• Un número rojo indica que el impuesto es demasiado alto y los edificios se quejarán.\n• Nuevo en las opciones: un control de ingresos separado para viviendas, comercios, industria y oficinas.\n• También se puede cambiar el impuesto de los comercios de turismo, ocio y ecológicos: con el control de nivel 1 del comercio de baja densidad.\n• Nada cambia en tu ciudad hasta que muevas un control.", "• Nouveau dans la fenêtre Économie → Impôts : un curseur pour chaque niveau de bâtiment, pour taxer différemment les logements pauvres et riches ou les petites et grandes entreprises.\n• Un nombre rouge indique que l’impôt est trop élevé et que les bâtiments vont se plaindre.\n• Nouveau dans les options : un curseur de recettes séparé pour les logements, commerces, industries et bureaux.\n• L’impôt des commerces de tourisme, de loisirs et bio peut aussi être modifié : avec le curseur de niveau 1 du commerce à faible densité.\n• Rien ne change dans votre ville tant que vous ne déplacez pas un curseur.", "• 경제 → 세금 창의 신규 기능: 건물 레벨마다 별도의 세금 슬라이더가 있어 가난한 주택과 부유한 주택, 작은 회사와 큰 회사에 다른 세율을 매길 수 있습니다.\n• 빨간 숫자는 세금이 너무 높아 건물이 불평한다는 뜻입니다.\n• 옵션의 신규 기능: 주택, 상점, 산업, 사무실별 수입 슬라이더.\n• 관광, 여가, 유기농 상점의 세금도 바꿀 수 있습니다: 저밀도 상업의 레벨 1 슬라이더를 사용하세요.\n• 슬라이더를 움직이기 전까지 도시에는 아무 변화가 없습니다.", "• Novo na janela Economia → Impostos: controles separados para cada nível de edifício, para cobrar diferente de casas pobres e ricas ou de empresas pequenas e grandes.\n• Um número vermelho mostra que o imposto está alto demais e os edifícios vão reclamar.\n• Novo nas opções: um controle de receita separado para casas, lojas, indústria e escritórios.\n• O imposto das lojas de turismo, lazer e orgânicas também pode ser mudado: com o controle de nível 1 do comércio de baixa densidade.\n• Nada muda na sua cidade até você mover um controle.", "• Новое в окне Экономика → Налоги: отдельный ползунок для каждого уровня зданий – бедное и богатое жильё, малые и крупные фирмы можно облагать по-разному.\n• Красное число показывает, что налог слишком высок и здания будут жаловаться.\n• Новое в настройках: отдельный ползунок доходов для жилья, магазинов, промышленности и офисов.\n• Налог для магазинов туризма, отдыха и эко тоже можно менять: ползунком уровня 1 торговли низкой плотности.\n• В городе ничего не меняется, пока вы не передвинете ползунок.", "• 经济 → 税收窗口新增：每个建筑级别都有单独的税率滑块，可对贫富住宅、大小公司征收不同的税。\n• 红色数字表示税率过高，建筑会抱怨。\n• 选项新增：住宅、商店、工业和办公各有单独的收入滑块。\n• 旅游、休闲和有机商店的税率也可以更改：使用低密度商业的 1 级滑块。\n• 在你移动滑块之前，城市不会有任何变化。");
            return d;
        }
    }
}
