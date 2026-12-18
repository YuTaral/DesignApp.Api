using Own = DesignApp.Api.Constants;
using App = DesignApp.Application.Constants;
using Dom = DesignApp.Domain.Constants;
using Infra = DesignApp.Infrastructure.Constants;

namespace DesignApp.Api;

public static partial class Constants
{
    /// <summary>The languages the API can answer in, and the texts it has translated (English is the source).</summary>
    public static class Languages
    {
        /// <summary>The header the web app sends its language in.</summary>
        public const string Header = "Accept-Language";

        /// <summary>The code of English, the language the texts are written in.</summary>
        public const string English = "en";

        /// <summary>The code of Bulgarian.</summary>
        public const string Bulgarian = "bg";

        /// <summary>The Bulgarian text of every English message and problem title the people see, by the English text.</summary>
        public static readonly IReadOnlyDictionary<string, string> BulgarianTexts = new Dictionary<string, string>
        {
            [Own.Titles.InvalidRequest] = "Невалидна заявка",
            [Own.Titles.FloorRefused] = "Етажът не може да се промени",
            [Own.Titles.ProductFailed] = "Продуктът не може да се сподели",
            [Own.Titles.DescribeFailed] = "Предметът не може да се създаде",
            [Own.Titles.PlanDesignRefused] = "В този дизайн не може да се добави стая",
            [Own.Titles.GenerateFailed] = "Снимката не може да се направи",
            [Own.Titles.PanoramaViewFailed] = "Този изглед не може да се запази",
            [Own.Titles.ChangeFailed] = "Снимката не може да се промени",
            [Own.Titles.RedesignFailed] = "Снимката не може да се преобзаведе",
            [Own.Titles.Conflict] = "Променено едновременно",
            [Own.Titles.ChooseFailed] = "Тази снимка не може да се използва",
            [Own.Titles.DeleteTakeFailed] = "Снимката не може да се изтрие",
            [Own.Titles.PlanDesignFailed] = "Не може да се запази в дизайна",
            [Own.Titles.SignUpFailed] = "Регистрацията не успя",
            [Own.Titles.SignInFailed] = "Влизането не успя",
            [Own.Titles.ResetFailed] = "Паролата не може да се нулира",
            [Own.Titles.InvalidAi] = "Невалиден ИИ",
            [Own.Titles.AiNotAvailable] = "ИИ не е наличен",
            [Own.Titles.PhotoTooLarge] = "Снимката е твърде голяма",
            [Own.Titles.InvalidPhoto] = "Невалидна снимка",

            [Own.Messages.ChangedMeanwhile] = "Това е променено другаде по едно и също време. Презаредете страницата и опитайте отново.",
            [Own.Messages.WrongCredentials] = "Грешен имейл или парола.",
            [Own.Messages.LockedOut] = "Твърде много грешни пароли. Опитайте отново след няколко минути.",
            [Own.Messages.EnterEmail] = "Въведете имейла си.",
            [Own.Messages.EnterPassword] = "Въведете паролата си.",
            [Own.Messages.EmailTaken] = "Вече има акаунт с този имейл. Влезте вместо това.",
            [Own.Messages.InvalidEmail] = "Въведете валиден имейл адрес.",
            [Own.Messages.PasswordTooShort] = $"Използвайте парола от поне {Own.Accounts.MinPasswordLength} знака.",
            [Own.Messages.ResetLinkInvalid] = "Тази връзка вече не работи. Поискайте нова.",
            [Own.Messages.GoogleFailed] = "Влизането с Google не успя. Опитайте отново.",
            [Own.Messages.GoogleUsePassword] = "Този имейл вече има акаунт. Влезте с паролата му или използвайте „Забравена парола?“.",
            [Own.Messages.RealAiNotSetUp] = "Истинският ИИ още не е настроен: добавете ключовете на Anthropic и fal.ai в потребителските тайни на API.",
            [Own.Messages.RoomNotFound] = "Не намерихме тази стая.",
            [Own.Messages.PhotoTooLarge] = $"Снимките могат да са до {App.Photos.MaxUploadMegabytes} МБ.",

            [App.Messages.ProductSuggestSignIn] = "Влезте, за да предлага ИИ подробности.",
            [App.Messages.ProductSuggestFailed] = "ИИ не успя да разчете този продукт. Попълнете подробностите сами.",
            [App.Messages.ProductSignIn] = "Влезте, за да качвате продукти: всеки може да ги използва.",
            [App.Messages.ProductLimit] = $"Можете да качите до {Dom.Products.MaxPerOwner} продукта. Първо премахнете един.",
            [App.Messages.ObjectDescription] = $"Опишете предмета в до {App.Builder.MaxDescriptionLength} знака.",
            [App.Messages.PhotoInstructions] = $"Допълнителните указания за снимката са до {App.Builder.MaxInstructionsLength} знака.",
            [App.Messages.PhotoBoxes] = "Всяка рамка на предмет трябва да назовава предмет от стаята и да е вътре в картината.",
            [App.Messages.PhotoMasks] = $"Маските на предметите трябва да са PNG до {App.Builder.MaxMasksBytes / (1024 * 1024)} МБ.",
            [App.Messages.PhotoShot] = "Изберете една от стените на стаята и откъде да се снима.",
            [App.Messages.PhotoSeed] = "Началното число на снимката е цяло число от 0 нагоре.",
            [App.Messages.UnknownPhotoStyle] = "Изберете един от стиловете.",
            [App.Messages.AutomaticChoices] = "Изберете стил на дизайн и цветова палитра за автоматичния дизайн.",
            [App.Messages.InvalidPhotoPalette] = "Изберете палитра с четири валидни цвята.",
            [App.Messages.RedesignNothing] = "Изберете стил, палитра или част за промяна, или опишете промяната.",
            [App.Messages.RedesignChoices] = "Изберете вида стая и валидни опции за преобзавеждането.",
            [App.Messages.UnknownPhotoLook] = "Непознат режим на създаване на снимка.",
            [App.Messages.GuideImage] = "3D изгледът на стаята не пристигна. Опитайте отново.",
            [App.Messages.ChangeWords] = $"Опишете промяната в от 1 до {App.Builder.MaxInstructionsLength} знака.",
            [App.Messages.PhotoNote] = $"Бележката към снимка е до {Dom.Rooms.MaxTakeNoteLength} знака.",
            [App.Messages.NotThisPlansRoom] = "Тази стая не съдържа снимките на този план на стая.",
            [App.Messages.ReplacedRoomMissing] = "Стаята, която тези снимки трябваше да заменят, вече я няма. Отворете конструктора на стаи отново от дизайна, за да изберете.",
            [App.Messages.PanoramaFaces] = $"Автоматичната снимка на 360° изисква {App.Panoramas.Faces.Count} PNG изгледа от {App.Panoramas.FaceWidth} × {App.Panoramas.FaceHeight} пиксела, всеки до {App.Panoramas.MaxFaceBytes / (1024 * 1024)} МБ.",
            [App.Messages.PanoramaGuide] = $"Изгледът на 360° трябва да е PNG два пъти по-широк, отколкото висок, до {App.Panoramas.MaxGuideBytes / (1024 * 1024)} МБ.",
            [App.Messages.PanoramaSpot] = "Камерата на 360° трябва да е вътре в стените на стаята.",
            [App.Messages.PanoramaStart] = $"Изгледът на 360° трябва да започва най-много на {Dom.Rooms.MaxPanoramaStartYaw:0}° от средата си.",
            [App.Messages.PanoramaPicture] = "360° снимката, направена от ИИ, не можа да се прочете. Опитайте отново.",
            [App.Messages.NoPanorama] = "Тази стая няма 360° снимка.",
            [App.Messages.PanoramaView] = $"Запазеният изглед трябва да стои далеч от шева отзад и от направо нагоре и надолу и да има обектив от {App.Panoramas.MinFov:0}° до {App.Panoramas.MaxFov:0}°.",
            [App.Messages.NotFromPlan] = "Тази стая не е направена от план на стая, който все още съществува.",
            [App.Messages.PlanDesignMissing] = "Този дизайн не е намерен: може да е изтрит. Отворете го от „Моите дизайни“ и опитайте отново.",
            [App.Messages.EmptyPlan] = "Първо поставете поне един предмет в стаята.",
            [App.Messages.LastTake] = "Стаята пази поне една снимка. За да я премахнете, премахнете стаята от дизайна ѝ.",
            [App.Messages.RoomInADesign] = "Тази стая вече е в дизайн.",

            [Dom.Messages.NameLength] = $"Името на дизайна трябва да е от 1 до {Dom.Designs.MaxNameLength} знака.",
            [Dom.Messages.DescriptionLength] = $"Описанието може да е най-много {Dom.Designs.MaxDescriptionLength} знака.",
            [Dom.Messages.NotYourRoom] = "Дизайните могат да съдържат само ваши стаи.",
            [Dom.Messages.RoomAlreadyInThisDesign] = "Тази стая вече е в дизайна.",
            [Dom.Messages.DesignFull] = $"Един дизайн може да съдържа най-много {Dom.Designs.MaxRooms} стаи.",
            [Dom.Messages.RoomNotInDesign] = "Тази стая не е в дизайна.",
            [Dom.Messages.LastRoom] = "Дизайнът има нужда от поне една стая. Изтрийте дизайна вместо това.",
            [Dom.Messages.FloorName] = $"Името на етажа трябва да е от 1 до {Dom.Floors.MaxNameLength} знака.",
            [Dom.Messages.FloorFull] = $"Един етаж може да съдържа най-много {Dom.Floors.MaxRooms} стаи.",
            [Dom.Messages.RoomTwiceOnFloor] = "Тази стая вече е на етажа.",
            [Dom.Messages.FloorPlace] = "Това място на етажа не е позволено.",
            [Dom.Messages.NotYourFloorRoom] = "Етажите могат да съдържат само ваши стаи.",
            [Dom.Messages.RoomOnAnotherFloor] = "Тази стая е на друг етаж. Първо я махнете оттам.",
            [Dom.Messages.TooManyFloors] = $"Един дизайн може да има най-много {Dom.Floors.MaxPerDesign} етажа.",
            [Dom.Messages.FloorDesignMissing] = "Изберете един от вашите дизайни за етажа.",
            [Dom.Messages.RoomInAnotherDesign] = "Тази стая принадлежи на друг дизайн.",
            [Dom.Messages.PlanWalls] = $"Стените са дълги от {Dom.Plans.MinWallMetres} до {Dom.Plans.MaxWallMetres} м, а таванът е висок от {Dom.Plans.MinHeightMetres} до {Dom.Plans.MaxHeightMetres} м.",
            [Dom.Messages.PlanName] = $"Името на стаята е до {Dom.Plans.MaxNameLength} знака.",
            [Dom.Messages.PlanItems] = $"Една стая съдържа най-много {Dom.Plans.MaxItems} предмета.",
            [Dom.Messages.PlanItemLabel] = $"Дайте на всеки предмет име до {Dom.Plans.MaxLabelLength} знака.",
            [Dom.Messages.PlanItemSize] = $"Страните на предмета са от {Dom.Plans.MinItemCentimetres} до {Dom.Plans.MaxItemCentimetres} см.",
            [Dom.Messages.PlanItemPlacement] = "Предметът има позиция, позната форма и завъртане от 0, 90, 180 или 270 градуса.",
            [Dom.Messages.PlanWallPlacement] = "Прозорците, вратите и нещата по стените са на една от стените на стаята, а останалите предмети стоят на пода.",
            [Dom.Messages.PlanMountedDepth] = $"Нещо, закачено на стена, стърчи най-много {Dom.Plans.MaxMountedDepth:0} см.",
            [Dom.Messages.PlanOutline] =
                $"Стените на стаята трябва да вървят право по или надолу по плана и да завиват под прав ъгъл, всяка дълга поне {Dom.Plans.MinWallSegmentCentimetres:0} см " +
                $"и без да се пресичат, с най-много {Dom.Plans.MaxCorners} ъгъла и стая с размер от {Dom.Plans.MinWallMetres} до {Dom.Plans.MaxWallMetres} м.",
            [Dom.Messages.PlanItemMaterial] = $"Материалът на предмета е до {Dom.Plans.MaxMaterialLength} знака.",
            [Dom.Messages.PlanWorktop] = $"Само кухненски шкаф на пода има работен плот, с материал до {Dom.Plans.MaxMaterialLength} знака и борд от списъка.",
            [Dom.Messages.PlanKitchen] =
                $"Само обикновен блок на пода може да е вградена кухня, с от 1 до {Dom.Plans.MaxKitchenColumns} модула от {Dom.Plans.MinKitchenColumnCentimetres:0} до " +
                $"{Dom.Plans.MaxKitchenColumnCentimetres:0} см от списъците; високият модул няма нищо над или до себе си на стената, нищо не стои върху котлон, модулите дават общата му ширина, вторият ред " +
                $"стенни шкафове стои върху първия ред шкафове или отворени рафтове, а редът е висок от {Dom.Plans.MinKitchenWallRowCentimetres:0} до {Dom.Plans.MaxKitchenWallRowCentimetres:0} см (или автоматично).",
            [Dom.Messages.PlanStairs] = "Само стълбище има цветове за стъпала и челни плоскости.",
            [Dom.Messages.PlanCovering] = $"Само прозорец има завеси или щори, от предложените видове и дължини, с плат до {Dom.Plans.MaxMaterialLength} знака.",
            [Dom.Messages.PlanCeilingLight] = "Таванната лампа виси от тавана: не е на стена, започва от тавана и няма декорации.",
            [Dom.Messages.PlanZoneMaterial] = "Зоната на пода има нужда от материал за под (например плочки), а зоната на стената от покритие за стена (например тухла); и двете нямат декорации.",
            [Dom.Messages.PlanItemInstructions] = $"Използвайте до {Dom.Plans.MaxPhotoInstructions} знака за указанията към снимката на продукта.",
            [Dom.Messages.PlanItemDecorations] = $"Един предмет може да има до {Dom.Plans.MaxDecorations} различни декорации, всяка до {Dom.Plans.MaxDecorationLength} знака.",
            [Dom.Messages.PlanItemParts] = $"Частите на ъглов предмет трябва да са поне по {Dom.Plans.MinPartCentimetres:0} см и да се събират в него, а шезлонгът да е поне колкото ъгловата част.",
            [Dom.Messages.PlanItemForm] = "Само дивани, маси и шкафове могат да са Г-образни. Само дивани могат да са П-образни. Собствени очертания на плот има само при масите.",
            [Dom.Messages.PlanTableEqualSides] = "Квадратен или кръгъл плот трябва да има равна ширина и дълбочина.",
            [Dom.Messages.PlanLook] = "Изберете един от видовете под и една от стените на стаята, към която да гледате.",
            [Dom.Messages.PlanFinish] = "Изберете едно от покритията за стена, таванните лампи и времената от денонощието.",
            [Dom.Messages.PlanOwnWalls] = "Всяка стена със собствено покритие трябва да е една от стените на стаята, веднъж.",
            [Dom.Messages.PlanDetails] = "Изберете стил на тавана, первази (всеки веднъж), ламперия и рамки от списъците.",
            [Dom.Messages.PlanFittings] = "Изберете фронтове на шкафове, дръжки, обков, мивка, смесител, умивалник и шарка на плочките от списъците.",
            [Dom.Messages.PlanObjectStyle] = "Изберете стил на предмета от списъка.",
            [Dom.Messages.PlanSheen] = "Изберете мат, сатен или гланц за блясъка на предмета.",
            [Dom.Messages.PlanFloorMaterial] = "Изберете материала на пода от списъка на неговия вид и блясъка на боята от списъка.",
            [Dom.Messages.PlanArchway] = "Арката е отвор в стената: няма декорации.",
            [Dom.Messages.UnknownRoomType] = "Изберете вида на стаята от списъка.",
            [Dom.Messages.RoomNeedsId] = "Стаята има нужда от идентификатор.",
            [Dom.Messages.PhotoSize] = "Размерите на снимката трябва да са положителни.",
            [Dom.Messages.TakeFields] = $"Снимката има нужда от ключ за съхранение, размер и бележка до {Dom.Rooms.MaxTakeNoteLength} знака.",
            [Dom.Messages.TakeOfOtherRoom] = "Тази снимка принадлежи на друга стая.",
            [Dom.Messages.PanoramaFields] = "360° снимката има нужда от ключ за съхранение, трябва да е два пъти по-широка, отколкото висока, и да започва с гръб към шева си.",
            [Dom.Messages.PanoramaNeedsPlan] = "Само стая, направена в конструктора на стаи, може да има 360° снимка.",
            [Dom.Messages.ProductFields] = $"Продуктът има нужда от име до {Dom.Products.MaxNameLength} знака, изображение и категория.",
            [Dom.Messages.ProductText] = $"Материалът на продукта може да е до {Dom.Products.MaxMaterialLength} знака, а бележките му до {Dom.Products.MaxNotesLength}.",
            [Dom.Messages.ProductShape] = "Продуктът стои на пода като блок или кръгла форма, или виси на стена като блок.",
            [Dom.Messages.PlanItemProduct] = "Предмет, направен от качен продукт, трябва да стои на пода като блок или кръгла форма, или да виси на стена като блок.",
            [Dom.Messages.ProductSelection] = "Маркираната част от снимката на продукта трябва да е вътре в снимката.",
            [Dom.Messages.ProductMissing] = "Този продукт не е ваш за промяна или е премахнат.",
            [Dom.Messages.ProductSize] = $"Всяка страна на продукта трябва да е между {Dom.Products.MinSize} и {Dom.Products.MaxSize} см.",

            [Infra.Messages.NotARoom] = "Това не прилича на снимка на стая. Качете снимка на интериора на стая.",
            [Infra.Messages.UnsupportedPhoto] = "Този файл не е снимка, която можем да прочетем. Използвайте JPEG, PNG или WebP изображение.",
            [Infra.Messages.EmptyFile] = "Файлът е празен.",
            [Infra.Messages.TooManyPixels] = $"Тази снимка има твърде много пиксели. Използвайте снимка под {App.Photos.MaxSourceMegapixels} мегапиксела.",
            [Infra.Messages.DamagedPhoto] = "Тази снимка е повредена и не може да се прочете.",
        };

        /// <summary>
        /// The Bulgarian form of the messages that carry a name or a number, as a pattern over the English text with the
        /// captured parts, and the Bulgarian text to put them in.
        /// </summary>
        public static readonly IReadOnlyList<(string Pattern, string Bulgarian)> BulgarianPatterns =
        [
            (@"^The (.+) doesn't fit on its wall: keep it between the wall's ends and under the ceiling\.$", "„$1“ не се събира на стената си: дръжте го между краищата на стената и под тавана."),
            (@"^This photo is too small\. Use one at least (\d+) pixels on each side\.$", "Тази снимка е твърде малка. Използвайте снимка с поне $1 пиксела от всяка страна."),
            (@"^'(.*)' is not a #RRGGBB color\.$", "„$1“ не е цвят във вида #RRGGBB."),
            (@"^Unknown AI ""(.*)""\. Use Fake or Real\.$", "Непознат ИИ „$1“. Използвайте Fake или Real."),
            (@"^This server only uses the (.+) AI\.$", "Този сървър използва само ИИ от вида: $1."),
            (@"^""(.*)"" is full, so these photos weren't added to it\. (.*)$", "„$1“ е пълен, затова тези снимки не бяха добавени към него. {rest}"),
            (@"^""(.*)"" is full\. (.*)$", "„$1“ е пълен. {rest}"),
        ];
    }
}
