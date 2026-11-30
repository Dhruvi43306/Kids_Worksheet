using kids_app.Models;

namespace kids_app.Services
{
    public partial class EarlyLevelWorksheetGenerationService
    {
        private GeneratedQuestion GeneratePictureBasedWritingQuestion(int questionNumber,int questionTypeId,string questionTypeCode,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            questionTypeCode = (questionTypeCode ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!PictureBasedWritingDifficultyConfig.DifficultySettings.TryGetValue(
                    levelId, out var levelSettings) ||
                !levelSettings.TryGetValue(actualDifficulty, out var settings))
            {
                throw new InvalidOperationException(
                    $"Picture-based writing settings not found for Level {levelId}, Difficulty {actualDifficulty}.");
            }

            var picturePools = new Dictionary<int, List<(string Picture, string Scene, List<string> Details, List<string> SentenceStarters, List<string> ReferenceSentences)>>
            {
                // LEVEL 1
                [1] = new()
        {
            ("🌳🐦🌼", "A garden",
                new List<string> { "A bird", "Flowers", "A tree", "Sunshine", "Green grass" },
                new List<string> { "I see ______.", "The bird ______.", "There are ______." },
                new List<string> { "I see a garden.", "The bird sits in a tree.", "There are colourful flowers." }),

            ("🐶⚽🌳", "A dog playing",
                new List<string> { "A dog", "A ball", "Grass", "A tree", "Play" },
                new List<string> { "The dog ______.", "It has ______.", "I like ______." },
                new List<string> { "The dog plays.", "It has a ball.", "I like the dog." }),

            ("🐱🪟☀️", "A cat near a window",
                new List<string> { "A cat", "A window", "Sunlight", "Sleep", "A house" },
                new List<string> { "The cat ______.", "I see ______.", "It is ______." },
                new List<string> { "The cat sleeps.", "I see a cat.", "It is sunny." }),

            ("🍎🍌🍇", "A fruit basket",
                new List<string> { "Apples", "Bananas", "Grapes", "Fruit", "A basket" },
                new List<string> { "I see ______.", "The fruits ______.", "My favourite fruit ______." },
                new List<string> { "I see fruits.", "The fruits are fresh.", "My favourite fruit is an apple." }),

            ("🏠👨‍👩‍👧", "A family at home",
                new List<string> { "A family", "A house", "People", "Together", "Home" },
                new List<string> { "My family ______.", "We are ______.", "I see ______." },
                new List<string> { "My family is happy.", "We are together.", "I see my family." }),

            ("🐠🌊🐚", "Under the sea",
                new List<string> { "Fish", "Water", "Shells", "Sea", "Swim" },
                new List<string> { "The fish ______.", "I see ______.", "The sea ______." },
                new List<string> { "The fish swims.", "I see shells.", "The sea is blue." }),

            ("🚲👦🌳", "A boy riding a bicycle",
                new List<string> { "A boy", "A bicycle", "Ride", "Road", "Trees" },
                new List<string> { "The boy ______.", "He rides ______.", "I see ______." },
                new List<string> { "The boy rides.", "He rides a bicycle.", "I see trees." }),

            ("🌧️☂️👧", "A rainy day",
                new List<string> { "Rain", "An umbrella", "A girl", "Wet", "Clouds" },
                new List<string> { "It is ______.", "The girl ______.", "She has ______." },
                new List<string> { "It is rainy.", "The girl walks.", "She has an umbrella." }),

            ("🐄🌾🚜", "A farm",
                new List<string> { "A cow", "Grass", "A tractor", "A farm", "Animals" },
                new List<string> { "I see ______.", "The cow ______.", "The farm ______." },
                new List<string> { "I see a cow.", "The cow eats grass.", "The farm has animals." }),

            ("🎈👧🎂", "A birthday party",
                new List<string> { "Balloons", "A cake", "A girl", "Party", "Happy" },
                new List<string> { "The girl ______.", "There is ______.", "I see ______." },
                new List<string> { "The girl is happy.", "There is a cake.", "I see balloons." }),

            ("🦆🌊🌿", "Ducks near a pond",
                new List<string> { "Ducks", "A pond", "Water", "Plants", "Swim" },
                new List<string> { "The ducks ______.", "I see ______.", "The pond ______." },
                new List<string> { "The ducks swim.", "I see plants.", "The pond has water." }),

            ("🧒📚🏫", "Children at school",
                new List<string> { "Children", "Books", "School", "Read", "Study" },
                new List<string> { "The children ______.", "They are ______.", "I see ______." },
                new List<string> { "The children read.", "They are at school.", "I see books." }),

            ("🦋🌷🌞", "A butterfly in a garden",
                new List<string> { "A butterfly", "Flowers", "Sunshine", "Garden", "Fly" },
                new List<string> { "The butterfly ______.", "It is ______.", "I see ______." },
                new List<string> { "The butterfly flies.", "It is colourful.", "I see flowers." }),

            ("🍉🍓🥕", "Food on a table",
                new List<string> { "Watermelon", "Strawberries", "Carrots", "Food", "Eat" },
                new List<string> { "I see ______.", "The food ______.", "We can ______." },
                new List<string> { "I see food.", "The food is fresh.", "We can eat fruit." }),

            ("🐘🌳🌿", "An elephant in the forest",
                new List<string> { "An elephant", "Trees", "Leaves", "Forest", "Big" },
                new List<string> { "The elephant ______.", "It is ______.", "I see ______." },
                new List<string> { "The elephant is big.", "It is in the forest.", "I see trees." }),

            ("⚽👦👧", "Children playing football",
                new List<string> { "Children", "A football", "Play", "Friends", "Field" },
                new List<string> { "The children ______.", "They play ______.", "I see ______." },
                new List<string> { "The children play.", "They play football.", "I see friends." }),

            ("🌙⭐🏠", "A night sky",
                new List<string> { "The moon", "Stars", "Night", "Sky", "Bright" },
                new List<string> { "I see ______.", "The stars ______.", "It is ______." },
                new List<string> { "I see the moon.", "The stars shine.", "It is night." }),

            ("🐰🥕🌱", "A rabbit eating",
                new List<string> { "A rabbit", "A carrot", "Grass", "Eat", "Small" },
                new List<string> { "The rabbit ______.", "It eats ______.", "I see ______." },
                new List<string> { "The rabbit eats.", "It eats a carrot.", "I see grass." }),

            ("🚌🏫👧", "A school bus",
                new List<string> { "A bus", "School", "Children", "Travel", "Yellow" },
                new List<string> { "The bus ______.", "Children ______.", "I see ______." },
                new List<string> { "The bus is yellow.", "Children go to school.", "I see a bus." }),

            ("🧺🌻🌼", "Picking flowers",
                new List<string> { "Flowers", "A basket", "Yellow", "Pick", "Garden" },
                new List<string> { "I see ______.", "The flowers ______.", "She has ______." },
                new List<string> { "I see flowers.", "The flowers are yellow.", "She has a basket." }),

            ("🧤⛄❄️", "A snowman",
                new List<string> { "A snowman", "Snow", "Cold", "Winter", "Hat" },
                new List<string> { "The snowman ______.", "It is ______.", "I see ______." },
                new List<string> { "The snowman is cold.", "It is winter.", "I see snow." }),

            ("🐢🌿🌳", "A turtle in the garden",
                new List<string> { "A turtle", "Leaves", "Garden", "Slow", "Green" },
                new List<string> { "The turtle ______.", "It is ______.", "I see ______." },
                new List<string> { "The turtle is slow.", "It is green.", "I see leaves." }),

            ("🧁🍪🥛", "Snacks",
                new List<string> { "Cookies", "A cupcake", "Milk", "Food", "Eat" },
                new List<string> { "I see ______.", "We eat ______.", "The snacks ______." },
                new List<string> { "I see snacks.", "We eat cookies.", "The snacks are tasty." }),

            ("🌈☁️🌧️", "A rainbow",
                new List<string> { "A rainbow", "Clouds", "Rain", "Colours", "Sky" },
                new List<string> { "I see ______.", "The rainbow ______.", "The sky ______." },
                new List<string> { "I see a rainbow.", "The rainbow has colours.", "The sky is bright." }),

            ("🐓🐣🌾", "Chickens on a farm",
                new List<string> { "A chicken", "Chicks", "Farm", "Food", "Animals" },
                new List<string> { "The chicken ______.", "I see ______.", "The chicks ______." },
                new List<string> { "The chicken is on a farm.", "I see chicks.", "The chicks eat." })
        },

                // LEVEL 2
                [2] = new()
        {
            ("🏞️👨‍👩‍👧‍👦🧺", "A family picnic",
                new List<string> { "Family", "Picnic", "Food", "Park", "Together" },
                new List<string> { "The family ______.", "They are ______.", "I can see ______." },
                new List<string> { "The family enjoys a picnic.", "They are together in the park.", "I can see food." }),

            ("🚒🔥👨‍🚒", "Firefighters",
                new List<string> { "Firefighters", "Fire truck", "Fire", "Help", "Safety" },
                new List<string> { "The firefighters ______.", "They help ______.", "I can see ______." },
                new List<string> { "The firefighters work together.", "They help people.", "I can see a fire truck." }),

            ("🐒🌳🍌", "Monkeys in the forest",
                new List<string> { "Monkeys", "Trees", "Bananas", "Jump", "Forest" },
                new List<string> { "The monkeys ______.", "They are ______.", "I can see ______." },
                new List<string> { "The monkeys jump between trees.", "They are in the forest.", "I can see bananas." }),

            ("🏖️🌊🏄", "A beach",
                new List<string> { "Beach", "Waves", "Sand", "Swim", "Sun" },
                new List<string> { "People ______.", "The beach ______.", "I can see ______." },
                new List<string> { "People play on the beach.", "The beach is sunny.", "I can see waves." }),

            ("🛒🍎🥦", "Shopping at a market",
                new List<string> { "Market", "Vegetables", "Fruits", "Basket", "Shopping" },
                new List<string> { "People shop at the market.", "The basket ______.", "I can see ______." },
                new List<string> { "People shop at the market.", "The basket has vegetables.", "I can see fresh fruits." }),

            ("🏕️🌲🔥", "Camping",
                new List<string> { "Camping", "Tent", "Trees", "Nature", "Camp" },
                new List<string> { "The family ______.", "They are ______.", "I can see ______." },
                new List<string> { "The family is camping.", "They are in the forest.", "I can see a tent." }),

            ("🚂🧳🏞️", "A train journey",
                new List<string> { "Train", "Passengers", "Journey", "Mountains", "Travel" },
                new List<string> { "The train ______.", "People ______.", "I can see ______." },
                new List<string> { "The train travels through the mountains.", "People travel together.", "I can see mountains." }),

            ("🏥👩‍⚕️🩺", "A doctor helping a patient",
                new List<string> { "Doctor", "Patient", "Hospital", "Medicine", "Care" },
                new List<string> { "The doctor ______.", "She helps ______.", "I can see ______." },
                new List<string> { "The doctor examines the patient.", "She helps people.", "I can see a hospital." }),

            ("🏡🌱👨‍🌾", "Gardening",
                new List<string> { "Plants", "Garden", "Water", "Gardener", "Grow" },
                new List<string> { "The gardener ______.", "Plants ______.", "I can see ______." },
                new List<string> { "The gardener waters the plants.", "Plants grow in the garden.", "I can see flowers." }),

            ("🐝🌻🍯", "Bees collecting nectar",
                new List<string> { "Bees", "Flowers", "Nectar", "Honey", "Fly" },
                new List<string> { "The bees ______.", "They visit ______.", "I can see ______." },
                new List<string> { "The bees collect nectar.", "They visit flowers.", "I can see bees." }),

            ("🧑‍🍳🍲🥕", "Cooking",
                new List<string> { "Cook", "Kitchen", "Vegetables", "Food", "Prepare" },
                new List<string> { "The cook ______.", "He prepares ______.", "I can see ______." },
                new List<string> { "The cook prepares food.", "He prepares vegetables.", "I can see a kitchen." }),

            ("🏫📚🧑‍🎓", "A classroom",
                new List<string> { "Students", "Teacher", "Books", "Learning", "Classroom" },
                new List<string> { "The students ______.", "The teacher ______.", "I can see ______." },
                new List<string> { "The students learn together.", "The teacher explains a lesson.", "I can see books." }),

            ("🐬🌊🐟", "Ocean animals",
                new List<string> { "Dolphin", "Fish", "Ocean", "Water", "Swim" },
                new List<string> { "The dolphin ______.", "Animals ______.", "I can see ______." },
                new List<string> { "The dolphin swims.", "Animals live in the ocean.", "I can see fish." }),

            ("🚲🛣️🌳", "Cycling",
                new List<string> { "Bicycle", "Road", "Trees", "Ride", "Safety" },
                new List<string> { "The children ______.", "They ride ______.", "I can see ______." },
                new List<string> { "The children ride bicycles.", "They ride on the road.", "I can see trees." }),

            ("🦁🐘🦒", "Animals at a zoo",
                new List<string> { "Lion", "Elephant", "Giraffe", "Zoo", "Animals" },
                new List<string> { "The zoo ______.", "I can see ______.", "Animals ______." },
                new List<string> { "The zoo has animals.", "I can see a giraffe.", "Animals live in the zoo." }),

            ("🌽🥕🍅", "A vegetable garden",
                new List<string> { "Vegetables", "Garden", "Tomatoes", "Carrots", "Grow" },
                new List<string> { "The vegetables ______.", "The farmer ______.", "I can see ______." },
                new List<string> { "The vegetables grow.", "The farmer works in the garden.", "I can see carrots." }),

            ("🧹🏠👧", "Cleaning the house",
                new List<string> { "Cleaning", "House", "Broom", "Help", "Room" },
                new List<string> { "The girl ______.", "She helps ______.", "I can see ______." },
                new List<string> { "The girl cleans the room.", "She helps at home.", "I can see a broom." }),

            ("🎨🖌️🧒", "Painting",
                new List<string> { "Painting", "Colours", "Brush", "Picture", "Art" },
                new List<string> { "The child ______.", "He uses ______.", "I can see ______." },
                new List<string> { "The child paints a picture.", "He uses a brush.", "I can see colours." }),

            ("🛝👦👧🌳", "Playing in a park",
                new List<string> { "Park", "Children", "Slide", "Play", "Friends" },
                new List<string> { "The children ______.", "They play ______.", "I can see ______." },
                new List<string> { "The children play in the park.", "They play on the slide.", "I can see friends." }),

            ("🌅🦜🌴", "Birds in the morning",
                new List<string> { "Birds", "Sunrise", "Trees", "Morning", "Sing" },
                new List<string> { "The birds ______.", "The sun ______.", "I can see ______." },
                new List<string> { "The birds sing in the morning.", "The sun rises.", "I can see trees." }),

            ("🚣🌊👨", "Rowing a boat",
                new List<string> { "Boat", "Water", "Row", "River", "Travel" },
                new List<string> { "The man ______.", "He rows ______.", "I can see ______." },
                new List<string> { "The man rows a boat.", "He rows on the river.", "I can see water." }),

            ("🐕🏡🦴", "A dog in a yard",
                new List<string> { "Dog", "Bone", "Yard", "Play", "Home" },
                new List<string> { "The dog ______.", "It plays ______.", "I can see ______." },
                new List<string> { "The dog plays in the yard.", "It plays with a bone.", "I can see a house." }),

            ("🧑‍🚀🚀🌕", "A space trip",
                new List<string> { "Astronaut", "Rocket", "Moon", "Space", "Travel" },
                new List<string> { "The astronaut ______.", "The rocket ______.", "I can see ______." },
                new List<string> { "The astronaut travels in space.", "The rocket flies.", "I can see the moon." }),

            ("🌳🪺🐦", "Birds building a nest",
                new List<string> { "Birds", "Nest", "Tree", "Build", "Eggs" },
                new List<string> { "The birds ______.", "They build ______.", "I can see ______." },
                new List<string> { "The birds build a nest.", "They build it in a tree.", "I can see eggs." }),

            ("🏞️💧🌿", "A waterfall",
                new List<string> { "Waterfall", "Water", "Rocks", "Nature", "Forest" },
                new List<string> { "The waterfall ______.", "I can see ______.", "The forest ______." },
                new List<string> { "The waterfall flows.", "I can see rocks.", "The forest is green." })
        },

                // LEVEL 3
                [3] = new()
        {
            ("🏞️🧺👨‍👩‍👧", "A family picnic",
                new List<string> { "Family", "Picnic", "Food", "Park", "Enjoy" },
                new List<string> { "The family ______.", "During the picnic ______.", "I notice ______." },
                new List<string> { "The family enjoys a picnic.", "During the picnic they eat together.", "I notice food and trees." }),

            ("🌳🐿️🍂", "A squirrel in a tree",
                new List<string> { "Squirrel", "Leaves", "Nuts", "Tree", "Autumn" },
                new List<string> { "The squirrel ______.", "It collects ______.", "I notice ______." },
                new List<string> { "The squirrel climbs a tree.", "It collects nuts.", "I notice fallen leaves." }),

            ("🏖️🏰🌊", "Building a sandcastle",
                new List<string> { "Beach", "Sandcastle", "Waves", "Children", "Build" },
                new List<string> { "The children ______.", "They are building ______.", "The waves ______." },
                new List<string> { "The children build a sandcastle.", "They are building it on the beach.", "The waves move nearby." }),

            ("🚦🚗🚶", "A busy street",
                new List<string> { "Cars", "Traffic light", "Pedestrians", "Street", "Cross" },
                new List<string> { "The street ______.", "People ______.", "I notice ______." },
                new List<string> { "The street is busy.", "People cross carefully.", "I notice traffic lights." }),

            ("🧑‍🌾🌾🐄", "A farm in the countryside",
                new List<string> { "Farmer", "Crops", "Cow", "Farm", "Work" },
                new List<string> { "The farmer ______.", "On the farm ______.", "I notice ______." },
                new List<string> { "The farmer works on the farm.", "Crops grow in the fields.", "I notice animals." }),

            ("🏫👩‍🏫📖", "A teacher in a classroom",
                new List<string> { "Teacher", "Students", "Books", "Classroom", "Learning" },
                new List<string> { "The teacher ______.", "The students ______.", "I notice ______." },
                new List<string> { "The teacher explains the lesson.", "The students listen carefully.", "I notice books on the desks." }),

            ("🐦🌧️🌳", "Birds during rain",
                new List<string> { "Birds", "Rain", "Trees", "Shelter", "Weather" },
                new List<string> { "The birds ______.", "During the rain ______.", "I notice ______." },
                new List<string> { "The birds find shelter.", "During the rain they stay in trees.", "I notice wet leaves." }),

            ("🏕️🌲🦌", "Camping in a forest",
                new List<string> { "Camping", "Forest", "Tent", "Deer", "Nature" },
                new List<string> { "The family ______.", "Near the tent ______.", "I notice ______." },
                new List<string> { "The family camps in a forest.", "Near the tent a deer appears.", "I notice trees." }),

            ("🛍️👩‍🦱🍎", "Shopping for groceries",
                new List<string> { "Shopping", "Groceries", "Fruits", "Store", "Basket" },
                new List<string> { "The woman ______.", "She is buying ______.", "I notice ______." },
                new List<string> { "The woman shops for groceries.", "She is buying fresh fruits.", "I notice a basket." }),

            ("🐝🌼🌱", "A bee in a flower garden",
                new List<string> { "Bee", "Flowers", "Garden", "Pollination", "Nature" },
                new List<string> { "The bee ______.", "It visits ______.", "I notice ______." },
                new List<string> { "The bee visits flowers.", "It collects nectar.", "I notice a garden." }),

            ("🚂🏔️🌲", "A train through the mountains",
                new List<string> { "Train", "Mountains", "Trees", "Journey", "Travel" },
                new List<string> { "The train ______.", "During the journey ______.", "I notice ______." },
                new List<string> { "The train travels through mountains.", "During the journey passengers enjoy the view.", "I notice trees." }),

            ("🧑‍⚕️🏥👨‍👩‍👧", "A hospital visit",
                new List<string> { "Doctor", "Patient", "Hospital", "Care", "Health" },
                new List<string> { "The doctor ______.", "The patient ______.", "I notice ______." },
                new List<string> { "The doctor helps the patient.", "The patient receives care.", "I notice medical equipment." }),

            ("🎭🎤👧", "A school performance",
                new List<string> { "Performance", "Stage", "Students", "Audience", "Music" },
                new List<string> { "The students ______.", "On the stage ______.", "I notice ______." },
                new List<string> { "The students perform on stage.", "On the stage they sing.", "I notice an audience." }),

            ("🌳🪴💧", "Watering plants",
                new List<string> { "Plants", "Water", "Gardener", "Garden", "Growth" },
                new List<string> { "The gardener ______.", "Plants need ______.", "I notice ______." },
                new List<string> { "The gardener waters plants.", "Plants need water.", "I notice new leaves." }),

            ("🦒🦓🌿", "Animals eating at a zoo",
                new List<string> { "Giraffe", "Zebra", "Leaves", "Zoo", "Animals" },
                new List<string> { "The animals ______.", "At the zoo ______.", "I notice ______." },
                new List<string> { "The animals eat leaves.", "At the zoo visitors watch them.", "I notice a giraffe." }),

            ("🌊🐢🐠", "Life in the ocean",
                new List<string> { "Ocean", "Turtle", "Fish", "Coral", "Water" },
                new List<string> { "The ocean ______.", "Animals ______.", "I notice ______." },
                new List<string> { "The ocean has many animals.", "Animals swim near coral.", "I notice fish." }),

            ("🚲🌳👫", "Children cycling together",
                new List<string> { "Children", "Bicycles", "Road", "Friends", "Safety" },
                new List<string> { "The children ______.", "While cycling ______.", "I notice ______." },
                new List<string> { "The children cycle together.", "While cycling they wear helmets.", "I notice a road." }),

            ("🌦️🌈🌻", "After the rain",
                new List<string> { "Rain", "Rainbow", "Flowers", "Weather", "Sunshine" },
                new List<string> { "After the rain ______.", "The rainbow ______.", "I notice ______." },
                new List<string> { "After the rain a rainbow appears.", "The rainbow has colours.", "I notice flowers." }),

            ("🧑‍🍳🍽️🥗", "Preparing a meal",
                new List<string> { "Cook", "Vegetables", "Kitchen", "Meal", "Prepare" },
                new List<string> { "The cook ______.", "While preparing food ______.", "I notice ______." },
                new List<string> { "The cook prepares a meal.", "While preparing food the cook cuts vegetables.", "I notice a kitchen." }),

            ("🏡🧹🌷", "Cleaning the garden",
                new List<string> { "Garden", "Leaves", "Broom", "Cleaning", "Plants" },
                new List<string> { "The children ______.", "They clean ______.", "I notice ______." },
                new List<string> { "The children clean the garden.", "They clean fallen leaves.", "I notice plants." }),

            ("🧳🚉👨‍👩‍👧", "A family travelling",
                new List<string> { "Family", "Train station", "Suitcases", "Journey", "Travel" },
                new List<string> { "The family ______.", "At the station ______.", "I notice ______." },
                new List<string> { "The family travels together.", "At the station they wait for a train.", "I notice suitcases." }),

            ("🦉🌙🌳", "An owl at night",
                new List<string> { "Owl", "Night", "Tree", "Moon", "Bird" },
                new List<string> { "The owl ______.", "At night ______.", "I notice ______." },
                new List<string> { "The owl sits in a tree.", "At night it looks for food.", "I notice the moon." }),

            ("🧑‍🔬🔬🌱", "A science experiment",
                new List<string> { "Scientist", "Plants", "Experiment", "Growth", "Study" },
                new List<string> { "The scientist ______.", "During the experiment ______.", "I notice ______." },
                new List<string> { "The scientist studies plants.", "During the experiment the plant grows.", "I notice new leaves." }),

            ("🛝👦👧🌳", "Children at the playground",
                new List<string> { "Playground", "Children", "Slide", "Swing", "Friends" },
                new List<string> { "The children ______.", "At the playground ______.", "I notice ______." },
                new List<string> { "The children play at the playground.", "At the playground they use the swings.", "I notice friends." }),

            ("🌄🐐🌿", "Animals in the hills",
                new List<string> { "Hills", "Goats", "Grass", "Nature", "Animals" },
                new List<string> { "The goats ______.", "In the hills ______.", "I notice ______." },
                new List<string> { "The goats eat grass.", "In the hills animals graze.", "I notice green fields." })
        },

                // LEVEL 4
                [4] = new()
        {
            ("🏞️🌲🦌🌅", "A peaceful forest",
                new List<string> { "Forest", "Deer", "Sunlight", "Trees", "Wildlife" },
                new List<string> { "The forest ______.", "In the picture ______.", "One interesting detail ______." },
                new List<string> { "The forest is peaceful.", "In the picture a deer stands near the trees.", "One interesting detail is the sunlight." }),

            ("🏙️🚶🚦🚗", "A city street",
                new List<string> { "City", "Traffic", "Pedestrians", "Vehicles", "Crossing" },
                new List<string> { "The city street ______.", "People ______.", "One thing I notice ______." },
                new List<string> { "The city street is busy.", "People cross at the traffic lights.", "One thing I notice is the traffic." }),

            ("🌳🧑‍🌾🌷🐝", "A garden full of life",
                new List<string> { "Garden", "Plants", "Flowers", "Bee", "Growth" },
                new List<string> { "The gardener ______.", "The flowers ______.", "I think ______." },
                new List<string> { "The gardener cares for the plants.", "The flowers attract bees.", "I think the garden is healthy." }),

            ("🏕️🌌🔥🌲", "Camping under the stars",
                new List<string> { "Camping", "Stars", "Tent", "Campfire", "Night" },
                new List<string> { "The family ______.", "At night ______.", "The scene shows ______." },
                new List<string> { "The family camps outdoors.", "At night they see stars.", "The scene shows nature." }),

            ("🚢🌊🐬🌅", "A boat on the ocean",
                new List<string> { "Boat", "Ocean", "Dolphins", "Waves", "Journey" },
                new List<string> { "The boat ______.", "Near the boat ______.", "The scene suggests ______." },
                new List<string> { "The boat travels across the ocean.", "Near the boat dolphins swim.", "The scene suggests a peaceful journey." }),

            ("🏫🧑‍🎓📚🧑‍🏫", "Learning at school",
                new List<string> { "Students", "Teacher", "Classroom", "Learning", "Books" },
                new List<string> { "The students ______.", "During the lesson ______.", "The picture shows ______." },
                new List<string> { "The students learn together.", "During the lesson the teacher explains a topic.", "The picture shows a classroom." }),

            ("🐘🌿🌳🌧️", "Wild animals in a forest",
                new List<string> { "Elephant", "Forest", "Rain", "Leaves", "Wildlife" },
                new List<string> { "The elephant ______.", "The forest ______.", "I notice ______." },
                new List<string> { "The elephant walks through the forest.", "The forest is wet after rain.", "I notice green leaves." }),

            ("🏘️👨‍👩‍👧‍👦🌻🧹", "Neighbours working together",
                new List<string> { "Neighbours", "Community", "Garden", "Cleaning", "Teamwork" },
                new List<string> { "The neighbours ______.", "Together they ______.", "This picture shows ______." },
                new List<string> { "The neighbours work together.", "Together they clean the garden.", "This picture shows teamwork." }),

            ("🧑‍🚒🚒🏘️", "Firefighters helping",
                new List<string> { "Firefighters", "Fire truck", "Community", "Help", "Safety" },
                new List<string> { "The firefighters ______.", "Their job ______.", "The picture shows ______." },
                new List<string> { "The firefighters help the community.", "Their job is to keep people safe.", "The picture shows a fire truck." }),

            ("🌾🚜🐄🌤️", "A farm in the morning",
                new List<string> { "Farm", "Farmer", "Animals", "Crops", "Morning" },
                new List<string> { "The farmer ______.", "On the farm ______.", "The scene shows ______." },
                new List<string> { "The farmer works in the morning.", "On the farm animals eat.", "The scene shows rural life." }),

            ("🏖️🐢🌊♻️", "Keeping a beach clean",
                new List<string> { "Beach", "Cleaning", "Sea", "Waste", "Environment" },
                new List<string> { "The children ______.", "They help ______.", "This activity ______." },
                new List<string> { "The children clean the beach.", "They help protect the sea.", "This activity protects the environment." }),

            ("🧑‍🍳🥗🍅🍽️", "Preparing a healthy meal",
                new List<string> { "Healthy food", "Vegetables", "Kitchen", "Cooking", "Meal" },
                new List<string> { "The cook ______.", "The meal ______.", "The picture suggests ______." },
                new List<string> { "The cook prepares a healthy meal.", "The meal contains vegetables.", "The picture suggests healthy eating." }),

            ("🧳✈️🏔️👨‍👩‍👧", "A family holiday",
                new List<string> { "Family", "Travel", "Mountains", "Holiday", "Luggage" },
                new List<string> { "The family ______.", "During their holiday ______.", "The scene shows ______." },
                new List<string> { "The family travels to the mountains.", "During their holiday they explore nature.", "The scene shows a family trip." }),

            ("🐝🌸🌱🌳", "Pollination in a garden",
                new List<string> { "Bee", "Flowers", "Pollination", "Plants", "Nature" },
                new List<string> { "The bee ______.", "As it visits flowers ______.", "The picture shows ______." },
                new List<string> { "The bee visits flowers.", "As it visits flowers it helps pollination.", "The picture shows how nature works." }),

            ("🚂🏞️🌉🌲", "A train journey",
                new List<string> { "Train", "Bridge", "River", "Mountains", "Journey" },
                new List<string> { "The train ______.", "Along the journey ______.", "The scene shows ______." },
                new List<string> { "The train crosses a bridge.", "Along the journey passengers see mountains.", "The scene shows a beautiful landscape." }),

            ("🦁🐘🦒🏞️", "Wildlife at a nature park",
                new List<string> { "Wildlife", "Animals", "Nature park", "Habitat", "Observe" },
                new List<string> { "The animals ______.", "Visitors ______.", "The picture shows ______." },
                new List<string> { "The animals live in a nature park.", "Visitors observe them.", "The picture shows wildlife." }),

            ("🌳🪴💧🌻", "A community garden",
                new List<string> { "Community", "Garden", "Plants", "Water", "Care" },
                new List<string> { "People ______.", "The garden ______.", "The activity ______." },
                new List<string> { "People care for a community garden.", "The garden has many plants.", "The activity helps the community." }),

            ("🧑‍🔬🔬🧪🌱", "A plant experiment",
                new List<string> { "Scientist", "Experiment", "Plant", "Observation", "Growth" },
                new List<string> { "The scientist ______.", "During the experiment ______.", "The picture shows ______." },
                new List<string> { "The scientist studies a plant.", "During the experiment the plant grows.", "The picture shows scientific observation." }),

            ("🎭🎤🎼🏫", "A school concert",
                new List<string> { "Students", "Concert", "Music", "Stage", "Audience" },
                new List<string> { "The students ______.", "During the concert ______.", "The scene shows ______." },
                new List<string> { "The students perform at a concert.", "During the concert the audience listens.", "The scene shows teamwork." }),

            ("🌧️🌊🏡🌳", "Rainy weather",
                new List<string> { "Rain", "Water", "Trees", "Weather", "Clouds" },
                new List<string> { "The rain ______.", "After the rain ______.", "I notice ______." },
                new List<string> { "The rain falls heavily.", "After the rain water collects.", "I notice cloudy skies." }),

            ("🐦🪺🌳🌤️", "Birds in their habitat",
                new List<string> { "Birds", "Nest", "Trees", "Habitat", "Nature" },
                new List<string> { "The birds ______.", "In their habitat ______.", "The scene shows ______." },
                new List<string> { "The birds build a nest.", "In their habitat they find shelter.", "The scene shows nature." }),

            ("🛝👧👦🌳🏞️", "A playground",
                new List<string> { "Playground", "Children", "Games", "Friends", "Outdoor activities" },
                new List<string> { "The children ______.", "At the playground ______.", "The picture shows ______." },
                new List<string> { "The children play at the playground.", "At the playground they enjoy games.", "The picture shows outdoor activities." }),

            ("🌅🏞️🦌🌿", "Wildlife in the morning",
                new List<string> { "Morning", "Wildlife", "Deer", "Forest", "Sunrise" },
                new List<string> { "The deer ______.", "In the morning ______.", "The scene shows ______." },
                new List<string> { "The deer walks through the forest.", "In the morning the forest is peaceful.", "The scene shows wildlife." }),

            ("🏘️🌱🌷👨‍👩‍👧‍👦", "A neighbourhood garden",
                new List<string> { "Neighbours", "Garden", "Plants", "Flowers", "Community" },
                new List<string> { "The neighbours ______.", "Together they ______.", "The picture shows ______." },
                new List<string> { "The neighbours care for the garden.", "Together they plant flowers.", "The picture shows a community." }),

            ("🌍🌳♻️🧒", "Protecting the environment",
                new List<string> { "Environment", "Trees", "Recycling", "Children", "Nature" },
                new List<string> { "The children ______.", "They help ______.", "This picture reminds us ______." },
                new List<string> { "The children protect the environment.", "They help recycle waste.", "This picture reminds us to care for nature." })
        }
            };

            if (!picturePools.TryGetValue(levelId, out var pool))
                throw new InvalidOperationException(
                    $"Picture-based writing pool not found for Level {levelId}.");

            var selectedPictures = new List<(string Picture, string Scene, List<string> Details, List<string> SentenceStarters, List<string> ReferenceSentences)>();

            for (int attempt = 0; attempt < 50; attempt++)
            {
                selectedPictures = pool
                    .OrderBy(_ => Random.Shared.Next())
                    .Take(Math.Min(settings.ExerciseCount, pool.Count))
                    .ToList();

                string combination = questionTypeCode + "|" +
                    levelId + "|" + actualDifficulty + "|" +
                    string.Join("|", selectedPictures.Select(p => p.Scene));

                if (usedGameCombinations.Add(combination))
                    break;

                selectedPictures.Clear();
            }

            if (selectedPictures.Count == 0)
            {
                throw new InvalidOperationException(
                    "Unable to generate a unique picture-based writing worksheet. " +
                    "All available combinations may have been used.");
            }

            string questionText;
            object data;
            string correctAnswer;

            switch (questionTypeCode)
            {
                case "WRITE_ABOUT_PIC":
                    {
                        var items = selectedPictures.Select(p => new
                        {
                            picture = p.Picture,
                            scene = p.Scene,
                            writingLines = settings.WritingLines,
                            showGuide = settings.ShowGuide,
                            guide = settings.ShowGuide
                                ? p.Details.Take(settings.DetailCount).ToList()
                                : new List<string>()
                        }).ToList();

                        questionText = "Look at each picture and write about what is happening.";

                        data = new
                        {
                            renderKey = "WriteAboutPicture",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(" | ",
                            selectedPictures.Select(p => p.ReferenceSentences[0]));
                        break;
                    }

                case "DESCRIBE_WHAT_YOU_SEE":
                    {
                        var items = selectedPictures.Select(p => new
                        {
                            picture = p.Picture,
                            scene = p.Scene,
                            observationClues = p.Details.Take(settings.DetailCount).ToList(),
                            writingLines = settings.WritingLines,
                            showGuide = settings.ShowGuide
                        }).ToList();

                        questionText = "Observe each picture and describe what you see.";

                        data = new
                        {
                            renderKey = "DescribeWhatYouSee",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(" | ",
                            selectedPictures.Select(p => string.Join("; ", p.ReferenceSentences)));
                        break;
                    }

                case "WRITE_THREE_THINGS_ABOUT_PIC":
                    {
                        var items = selectedPictures.Select(p => new
                        {
                            picture = p.Picture,
                            scene = p.Scene,
                            prompts = p.Details.Take(3).ToList(),
                            writingLines = settings.WritingLines,
                            showGuide = settings.ShowGuide
                        }).ToList();

                        questionText = "Write three things you can see in each picture.";

                        data = new
                        {
                            renderKey = "WriteThreeThingsAboutPicture",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(" | ",
                            selectedPictures.Select(p => string.Join("; ", p.ReferenceSentences)));
                        break;
                    }

                case "COMPLETE_PICTURE_DESCRIPTION":
                    {
                        var items = selectedPictures.Select(p => new
                        {
                            picture = p.Picture,
                            scene = p.Scene,
                            sentenceStarters = p.SentenceStarters
                                .Take(settings.DetailCount)
                                .ToList(),
                            writingLines = settings.WritingLines,
                            showGuide = settings.ShowGuide
                        }).ToList();

                        questionText = "Complete the sentences to describe each picture.";

                        data = new
                        {
                            renderKey = "CompletePictureDscription",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(" | ",
                            selectedPictures.Select(p => string.Join("; ", p.ReferenceSentences)));
                        break;
                    }

                default:
                    throw new InvalidOperationException(
                        $"Unsupported picture-based writing question type: {questionTypeCode}");
            }

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                data,
                correctAnswer);
        }

        private GeneratedQuestion GenerateStoryWritingQuestion(int questionNumber,int questionTypeId,string questionTypeCode,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            questionTypeCode = (questionTypeCode ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!StoryWritingDifficultyConfig.DifficultySettings.TryGetValue(
                    levelId, out var levelSettings) ||
                !levelSettings.TryGetValue(actualDifficulty, out var settings))
            {
                throw new InvalidOperationException(
                    $"Story writing settings not found for Level {levelId}, Difficulty {actualDifficulty}.");
            }

            var storyPools = new Dictionary<int, List<(
                string Title,
                string Story,
                List<string> Events,
                List<string> Clues,
                List<string> Starters)>>
            {
                // LEVEL 1
                [1] = new()
        {
            ("The Lost Ball",
                "Tom played with his red ball in the park. The ball rolled under a bush. Tom looked for it. His friend helped him find it. They played happily again.",
                new() { "Tom played in the park.", "The ball rolled under a bush.", "Tom and his friend found the ball.", "They played happily." },
                new() { "Tom", "Red ball", "Park", "Bush", "Friend" },
                new() { "One day, Tom ______.", "His ball ______.", "His friend ______." }),

            ("The Hungry Cat",
                "A little cat was hungry. It saw a bowl of milk near a door. The cat drank the milk. It curled up and slept.",
                new() { "The cat felt hungry.", "It saw a bowl of milk.", "The cat drank the milk.", "It went to sleep." },
                new() { "Cat", "Milk", "Door", "Drink", "Sleep" },
                new() { "One morning, a cat ______.", "It found ______.", "After drinking, it ______." }),

            ("The Helpful Girl",
                "Mina saw an old woman carrying bags. Mina offered to help. She carried one bag to the woman's house. The woman thanked Mina.",
                new() { "Mina saw an old woman.", "The woman carried bags.", "Mina helped carry a bag.", "The woman thanked her." },
                new() { "Mina", "Old woman", "Bags", "Help", "Thank you" },
                new() { "Mina saw ______.", "She decided to ______.", "The woman ______." }),

            ("The Little Seed",
                "A little seed was planted in the soil. It received water and sunshine. A small plant grew. Soon it had beautiful flowers.",
                new() { "A seed was planted.", "It received water.", "Sunshine helped it grow.", "The plant had flowers." },
                new() { "Seed", "Soil", "Water", "Sunshine", "Flower" },
                new() { "A little seed ______.", "It needed ______.", "Soon it ______." }),

            ("The Picnic",
                "Sara and her family went to a park. They spread a blanket under a tree. They ate sandwiches and fruit. They cleaned up before going home.",
                new() { "Sara's family went to the park.", "They spread a blanket.", "They ate their picnic food.", "They cleaned up." },
                new() { "Family", "Park", "Blanket", "Food", "Clean" },
                new() { "Sara and her family ______.", "At the park they ______.", "Before leaving, they ______." }),

            ("The Clever Rabbit",
                "A rabbit found a carrot near a garden. It looked around carefully. The rabbit picked up the carrot and took it home. It shared the carrot with its friend.",
                new() { "The rabbit found a carrot.", "It looked around.", "It took the carrot home.", "It shared the carrot." },
                new() { "Rabbit", "Carrot", "Garden", "Home", "Friend" },
                new() { "A rabbit found ______.", "It looked ______.", "At home, it ______." }),

            ("The Rainy Day",
                "Dark clouds filled the sky. Ben took his umbrella. Rain began to fall. Ben walked safely to school with his umbrella.",
                new() { "Dark clouds appeared.", "Ben took an umbrella.", "Rain began to fall.", "Ben walked to school." },
                new() { "Clouds", "Umbrella", "Rain", "School", "Walk" },
                new() { "One day, ______.", "Ben took ______.", "He went ______." }),

            ("The Birthday Cake",
                "Nina wanted to surprise her brother. She made a birthday card. Her mother baked a cake. They surprised him when he came home.",
                new() { "Nina wanted a surprise.", "She made a card.", "Her mother baked a cake.", "They surprised her brother." },
                new() { "Nina", "Card", "Cake", "Brother", "Surprise" },
                new() { "Nina wanted to ______.", "She made ______.", "When her brother came home ______." }),

            ("The Bird's Nest",
                "A bird made a nest in a tree. It laid eggs in the nest. The eggs hatched into little chicks. The mother bird fed them.",
                new() { "The bird built a nest.", "It laid eggs.", "The eggs hatched.", "The mother fed the chicks." },
                new() { "Bird", "Nest", "Eggs", "Chicks", "Tree" },
                new() { "A bird ______.", "Inside the nest ______.", "After some days ______." }),

            ("The Toy Boat",
                "Jay made a toy boat from paper. He placed it in a small stream. The boat floated along the water. Jay watched it with a smile.",
                new() { "Jay made a paper boat.", "He placed it in the stream.", "The boat floated.", "Jay watched it." },
                new() { "Jay", "Paper", "Boat", "Stream", "Float" },
                new() { "Jay made ______.", "He put it ______.", "The boat ______." })
        },

                // LEVEL 2
                [2] = new()
        {
            ("The Missing Lunchbox",
                "Riya could not find her lunchbox at school. She checked her desk and bag. Her friend noticed it beside the library shelf. Riya thanked her friend and went to lunch.",
                new() { "Riya lost her lunchbox.", "She checked her desk and bag.", "Her friend found it near the library.", "Riya thanked her friend." },
                new() { "School", "Lunchbox", "Library", "Friend", "Find" },
                new() { "One morning, Riya ______.", "She searched ______.", "At last ______." }),

            ("The Brave Puppy",
                "A puppy heard a small bird chirping near a bush. The bird had fallen from a low branch. The puppy barked for help. A gardener placed the bird safely back in its nest.",
                new() { "The puppy heard a bird.", "The bird had fallen near a bush.", "The puppy called for help.", "The gardener returned the bird to its nest." },
                new() { "Puppy", "Bird", "Bush", "Gardener", "Nest" },
                new() { "A puppy heard ______.", "It noticed ______.", "Soon, a gardener ______." }),

            ("The School Garden",
                "The students decided to make a garden. They dug the soil and planted seeds. Each student watered the plants. After several weeks, vegetables grew.",
                new() { "Students planned a garden.", "They prepared the soil.", "They planted seeds.", "They watered the plants.", "Vegetables grew." },
                new() { "Students", "Soil", "Seeds", "Water", "Vegetables" },
                new() { "The students decided ______.", "First, they ______.", "After several weeks ______." }),

            ("A Day at the Zoo",
                "A family visited the zoo on Sunday. They saw monkeys, elephants and giraffes. The children read information about the animals. They took pictures before leaving.",
                new() { "The family visited the zoo.", "They saw different animals.", "The children learned about animals.", "They took pictures." },
                new() { "Family", "Zoo", "Animals", "Information", "Pictures" },
                new() { "On Sunday, ______.", "At the zoo they ______.", "Before leaving ______." }),

            ("The Kind Neighbour",
                "Mr. Das noticed that his neighbour's plants were dry. His neighbour was away on holiday. Mr. Das watered the plants every morning. The plants stayed healthy.",
                new() { "Mr. Das noticed dry plants.", "His neighbour was away.", "He watered the plants.", "The plants stayed healthy." },
                new() { "Neighbour", "Plants", "Water", "Holiday", "Care" },
                new() { "Mr. Das noticed ______.", "Since his neighbour was away ______.", "Every morning ______." }),

            ("The Kite",
                "A windy afternoon was perfect for flying a kite. Aman and his sister went to an open field. Their kite rose high into the sky. They took turns holding the string.",
                new() { "The afternoon was windy.", "Aman and his sister went to a field.", "The kite flew high.", "They shared the kite." },
                new() { "Wind", "Kite", "Field", "Sky", "Sister" },
                new() { "On a windy afternoon ______.", "They went ______.", "Their kite ______." }),

            ("The Library Visit",
                "The class visited the library. Each student chose a book. Meera picked a book about butterflies. She read it at home and shared interesting facts the next day.",
                new() { "The class visited a library.", "Students chose books.", "Meera chose a butterfly book.", "She shared facts." },
                new() { "Library", "Books", "Butterflies", "Reading", "Facts" },
                new() { "The class visited ______.", "Meera chose ______.", "The next day ______." }),

            ("The Broken Pencil",
                "Arun's pencil broke during a lesson. He could not finish his work. His classmate gave him an extra pencil. Arun finished the exercise and returned the pencil.",
                new() { "Arun's pencil broke.", "He could not finish his work.", "His classmate lent him a pencil.", "Arun finished and returned it." },
                new() { "Pencil", "Lesson", "Classmate", "Help", "Exercise" },
                new() { "During a lesson ______.", "Arun needed ______.", "His classmate ______." }),

            ("The Lost Puppy",
                "A family found a puppy near their gate. It had no collar. They gave it water and looked for its owner. A neighbour recognised the puppy and brought its owner.",
                new() { "The family found a puppy.", "It had no collar.", "They cared for it and searched for its owner.", "A neighbour helped reunite them." },
                new() { "Puppy", "Gate", "Water", "Owner", "Neighbour" },
                new() { "Near their gate ______.", "The family ______.", "A neighbour ______." }),

            ("The Clean Park",
                "Children noticed litter in the park. They asked their teacher to help. The teacher brought bags and gloves. Together, they cleaned the park and placed rubbish in bins.",
                new() { "Children saw litter.", "They asked their teacher for help.", "They collected rubbish.", "They put rubbish in bins." },
                new() { "Park", "Litter", "Teacher", "Bags", "Clean" },
                new() { "The children noticed ______.", "They asked ______.", "Together ______." })
        },

                // LEVEL 3
                [3] = new()
        {
            ("The Secret Map",
                "While cleaning the attic, Maya found a map inside an old book. She showed it to her brother. They followed the map to a garden behind their house. There they discovered a box filled with family photographs.",
                new() { "Maya found a map in an old book.", "She shared it with her brother.", "They followed the map.", "They discovered old family photographs." },
                new() { "Attic", "Map", "Brother", "Garden", "Photographs" },
                new() { "While cleaning ______.", "Maya showed ______.", "Following the map ______." }),

            ("The Flooded Path",
                "After heavy rain, a path near the village became muddy. Some children were unable to cross it easily. A few adults placed stones along the path. Everyone could walk safely afterward.",
                new() { "Heavy rain made the path muddy.", "Children struggled to cross.", "Adults placed stones.", "The path became safer." },
                new() { "Rain", "Muddy path", "Village", "Stones", "Help" },
                new() { "After heavy rain ______.", "The children ______.", "Some adults ______." }),

            ("The Science Fair",
                "Leena wanted to demonstrate how plants grow. She placed three pots in different conditions. She recorded their growth for two weeks. At the science fair, she explained what she learned.",
                new() { "Leena planned a plant experiment.", "She prepared three pots.", "She observed them for two weeks.", "She presented her findings." },
                new() { "Science fair", "Pots", "Plants", "Observation", "Experiment" },
                new() { "Leena wanted to ______.", "For her experiment ______.", "At the science fair ______." }),

            ("The Mountain Trail",
                "A family walked along a mountain trail. They noticed litter beside a stream. They collected the rubbish in a bag. When they reached the viewpoint, they enjoyed the scenery and reminded others to keep nature clean.",
                new() { "The family walked along a trail.", "They noticed rubbish.", "They collected the rubbish.", "They enjoyed the viewpoint." },
                new() { "Mountain", "Trail", "Stream", "Rubbish", "Nature" },
                new() { "During their walk ______.", "Beside the stream ______.", "At the viewpoint ______." }),

            ("The Unexpected Guest",
                "During dinner, the family heard a sound near the window. A small kitten was sitting outside. They gave it food and water. The next morning, they discovered a notice about a missing kitten nearby.",
                new() { "The family heard a sound.", "They found a kitten near the window.", "They gave it food and water.", "They found a missing kitten notice." },
                new() { "Dinner", "Window", "Kitten", "Food", "Notice" },
                new() { "During dinner ______.", "Near the window ______.", "The next morning ______." }),

            ("The Football Match",
                "The school team was nervous before the final match. Their coach reminded them to work together. They passed the ball carefully and encouraged each other. Although they did not win, they were proud of their teamwork.",
                new() { "The team felt nervous.", "The coach encouraged teamwork.", "Players passed and helped each other.", "They were proud of their teamwork." },
                new() { "Team", "Coach", "Football", "Match", "Teamwork" },
                new() { "Before the match ______.", "The coach ______.", "At the end ______." }),

            ("The Helpful Shopkeeper",
                "A traveller arrived at a small village without a water bottle. The shopkeeper offered a glass of water and explained the way to the bus stop. The traveller thanked him and reached the stop on time.",
                new() { "A traveller arrived in a village.", "He had no water.", "The shopkeeper helped him.", "The traveller reached the bus stop." },
                new() { "Traveller", "Village", "Water", "Shopkeeper", "Bus stop" },
                new() { "A traveller arrived ______.", "The shopkeeper noticed ______.", "With the help ______." }),

            ("The Little Inventor",
                "Nikhil wanted to make a simple alarm for his plant. He used a small bell and string. When the soil became dry, he checked the plant. His invention reminded him to water it.",
                new() { "Nikhil wanted to help his plant.", "He used a bell and string.", "He checked the soil.", "The invention reminded him to water the plant." },
                new() { "Inventor", "Plant", "Bell", "String", "Water" },
                new() { "Nikhil wanted to ______.", "He created ______.", "His invention ______." }),

            ("The River Rescue",
                "A plastic bottle floated along a river. A group of volunteers noticed the rubbish near the riverbank. They collected waste and sorted it for recycling. Their efforts helped make the riverbank cleaner.",
                new() { "Waste floated in the river.", "Volunteers noticed the rubbish.", "They collected and sorted waste.", "The riverbank became cleaner." },
                new() { "River", "Bottle", "Volunteers", "Recycling", "Riverbank" },
                new() { "Near the river ______.", "The volunteers ______.", "After their work ______." }),

            ("The Art Exhibition",
                "Students prepared paintings for an exhibition. They displayed pictures of nature, animals and city life. Families visited the school hall. The students proudly explained their artwork.",
                new() { "Students prepared paintings.", "They displayed different artwork.", "Families visited the exhibition.", "Students explained their paintings." },
                new() { "Paintings", "Exhibition", "School hall", "Families", "Artwork" },
                new() { "The students prepared ______.", "At the exhibition ______.", "Visitors ______." })
        },

                // LEVEL 4
                [4] = new()
        {
            ("The Forgotten Treasure",
                "During a school trip, two students discovered an old wooden box beneath a bench. They informed their teacher instead of opening it. The box contained historical letters donated to the school years earlier. The class learned how important it was to preserve local history.",
                new() { "Students discovered a wooden box.", "They informed their teacher.", "The box contained historical letters.", "The class learned about preserving history." },
                new() { "School trip", "Wooden box", "Teacher", "Letters", "History" },
                new() { "During a school trip ______.", "Instead of opening it ______.", "Inside the box ______.", "The class learned ______." }),

            ("The Stormy Night",
                "A sudden storm interrupted a village celebration. People moved decorations indoors and checked that everyone was safe. The following morning, neighbours worked together to repair damaged areas. The celebration continued later that week.",
                new() { "A storm interrupted the celebration.", "People moved decorations indoors.", "Neighbours repaired damaged areas.", "The celebration continued." },
                new() { "Storm", "Celebration", "Neighbours", "Repairs", "Together" },
                new() { "During a celebration ______.", "When the storm arrived ______.", "The next morning ______." }),

            ("The Wildlife Photographer",
                "A young photographer visited a forest with a guide. They waited quietly near a clearing. A deer appeared and moved through the trees. The photographer captured a picture without disturbing the animal.",
                new() { "The photographer visited a forest.", "The guide and photographer waited quietly.", "A deer appeared.", "The photographer captured a picture without disturbing it." },
                new() { "Photographer", "Forest", "Guide", "Deer", "Camera" },
                new() { "A young photographer ______.", "Near a clearing ______.", "When a deer appeared ______." }),

            ("The Community Library",
                "Residents noticed that children had few books to read in their neighbourhood. They organised a book collection. Volunteers repaired shelves and arranged the donated books. Soon, children gathered every afternoon to read.",
                new() { "Residents noticed a lack of books.", "They organised a book collection.", "Volunteers arranged the library.", "Children started reading there." },
                new() { "Neighbourhood", "Books", "Volunteers", "Shelves", "Reading" },
                new() { "Residents noticed ______.", "They organised ______.", "After the library opened ______." }),

            ("The Wrong Turn",
                "A family hiking in the hills realised they had taken the wrong path. They stopped instead of rushing ahead. They checked their map and asked a park ranger for guidance. They returned to the marked trail safely.",
                new() { "The family took the wrong path.", "They stopped and checked their map.", "They asked a ranger.", "They returned to the marked trail." },
                new() { "Hills", "Wrong path", "Map", "Ranger", "Trail" },
                new() { "While hiking ______.", "Instead of rushing ______.", "With the ranger's help ______." }),

            ("The Recycling Challenge",
                "A class challenged itself to reduce waste for a month. Students brought reusable bottles and sorted paper and plastic. They recorded the amount of waste they reduced. At the end of the month, they shared their results with the school.",
                new() { "The class started a recycling challenge.", "Students used reusable items.", "They sorted and recorded waste.", "They shared their results." },
                new() { "Challenge", "Reusable bottles", "Paper", "Plastic", "Results" },
                new() { "A class decided ______.", "Throughout the month ______.", "At the end ______." }),

            ("The Musical Surprise",
                "A student practised the piano every evening for a school event. She was nervous about performing in front of an audience. Her friends encouraged her. During the performance, she played confidently and received applause.",
                new() { "The student practised piano.", "She felt nervous.", "Her friends encouraged her.", "She performed confidently." },
                new() { "Piano", "Practice", "School event", "Friends", "Applause" },
                new() { "For the school event ______.", "Before performing ______.", "During the performance ______." }),

            ("The Seed Exchange",
                "Families in a neighbourhood decided to exchange seeds. Each family planted a different crop. They shared gardening advice and recorded their progress. By the end of the season, the community had a variety of vegetables to share.",
                new() { "Families organised a seed exchange.", "They planted different crops.", "They shared advice.", "They shared vegetables." },
                new() { "Seeds", "Families", "Crops", "Advice", "Vegetables" },
                new() { "Families decided ______.", "Each family ______.", "By the end of the season ______." }),

            ("The School Newspaper",
                "A group of students started a school newspaper. They interviewed teachers and wrote articles about school activities. Their editor checked the articles before printing. The newspaper helped students learn about events and express their ideas.",
                new() { "Students started a newspaper.", "They interviewed teachers.", "They wrote and checked articles.", "They published the newspaper." },
                new() { "Newspaper", "Interview", "Articles", "Editor", "School" },
                new() { "A group of students ______.", "They collected information ______.", "Before printing ______." }),

            ("The Bridge of Friendship",
                "Two neighbouring schools planned a joint sports day. At first, students stayed with their own teams. Organisers introduced mixed activities that encouraged cooperation. By the end of the day, students from both schools were cheering for one another.",
                new() { "Two schools planned a sports day.", "Students initially stayed with their teams.", "Organisers introduced mixed activities.", "Students cheered for one another." },
                new() { "Schools", "Sports day", "Activities", "Cooperation", "Friendship" },
                new() { "Two schools planned ______.", "At first ______.", "After mixed activities ______." })
        }
            };

            if (!storyPools.TryGetValue(levelId, out var pool))
                throw new InvalidOperationException(
                    $"Story pool not found for Level {levelId}.");

            var selectedStories = new List<(
                string Title,
                string Story,
                List<string> Events,
                List<string> Clues,
                List<string> Starters)>();

            for (int attempt = 0; attempt < 50; attempt++)
            {
                selectedStories = pool
                    .OrderBy(_ => Random.Shared.Next())
                    .Take(Math.Min(settings.StoryCount, pool.Count))
                    .ToList();

                string combination = questionTypeCode + "|" +
                    levelId + "|" + actualDifficulty + "|" +
                    string.Join("|", selectedStories.Select(s => s.Title));

                if (usedGameCombinations.Add(combination))
                    break;

                selectedStories.Clear();
            }

            if (selectedStories.Count == 0)
            {
                throw new InvalidOperationException(
                    "Unable to generate a unique story-writing worksheet. " +
                    "All available combinations may have been used.");
            }

            string questionText;
            object data;
            string correctAnswer;

            switch (questionTypeCode)
            {
                case "COMPLETE_A_SHORT_STORY":
                    {
                        var items = selectedStories.Select(s =>
                        {
                            string incompleteStory = s.Story;

                            // Replace a sentence in the story with a writing prompt.
                            var sentences = s.Story.Split(
                                new[] { ". " },
                                StringSplitOptions.RemoveEmptyEntries);

                            if (sentences.Length >= 3)
                            {
                                int missingIndex = sentences.Length / 2;

                                sentences[missingIndex] = "____________________________";

                                incompleteStory = string.Join(
                                    ". ",
                                    sentences);

                                if (!incompleteStory.EndsWith("."))
                                    incompleteStory += ".";
                            }

                            return new
                            {
                                storyTitle = s.Title,
                                storyText = incompleteStory,
                                writingLines = settings.WritingLines,
                                showGuide = settings.ShowGuide,
                                storyHints = settings.ShowGuide
                                    ? s.Clues.Take(settings.ClueCount).ToList()
                                    : new List<string>()
                            };
                        }).ToList();

                        questionText =
                            "Read each story and complete the missing part.";

                        data = new
                        {
                            renderKey = "CompleteShortStory",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(
                            " | ",
                            selectedStories.Select(s => s.Story));
                        break;
                    }

                case "ARRANGE_STORY_EVENTS_IN_ORDERS":
                    {
                        var items = selectedStories.Select(s =>
                        {
                            var shuffledEvents = s.Events
                                .OrderBy(_ => Random.Shared.Next())
                                .ToList();

                            // Ensure the event order differs from the correct sequence.
                            int attempts = 0;

                            while (shuffledEvents.SequenceEqual(s.Events) &&
                                   shuffledEvents.Count > 1 &&
                                   attempts < 20)
                            {
                                shuffledEvents = s.Events
                                    .OrderBy(_ => Random.Shared.Next())
                                    .ToList();

                                attempts++;
                            }

                            return new
                            {
                                storyTitle = s.Title,
                                events = shuffledEvents.Take(settings.EventCount).ToList(),
                                writingLines = 1
                            };
                        }).ToList();

                        questionText =
                            "Arrange the events in the correct order to retell each story.";

                        data = new
                        {
                            renderKey = "ArrangeStoryEventsOrder",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(
                            " | ",
                            selectedStories.Select(s => string.Join(" -> ", s.Events)));
                        break;
                    }

                case "WRITE_STORY_USING_PIC_CLU":
                    {
                        var items = selectedStories.Select(s => new
                        {
                            pictureClues = s.Clues.Take(settings.ClueCount).ToList(),
                            storyTitleHint = settings.ShowGuide ? s.Title : null,
                            writingLines = settings.WritingLines,
                            showGuide = settings.ShowGuide
                        }).ToList();

                        questionText =
                            "Use the clues to write your own story.";

                        data = new
                        {
                            renderKey = "WriteStoryUsingPictureClues",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(
                            " | ",
                            selectedStories.Select(s => s.Story));
                        break;
                    }

                case "GIVE_SUITABLE_TITLE_TO_A_STORY":
                    {
                        var items = selectedStories.Select(s => new
                        {
                            storyText = s.Story,
                            writingLines = 2
                        }).ToList();

                        questionText =
                            "Read each story and write a suitable title.";

                        data = new
                        {
                            renderKey = "GiveSuitableTitleToAStory",
                            items,
                            showGuide = settings.ShowGuide
                        };

                        correctAnswer = string.Join(
                            " | ",
                            selectedStories.Select(s => s.Title));
                        break;
                    }

                default:
                    throw new InvalidOperationException(
                        $"Unsupported story-writing question type: {questionTypeCode}");
            }

            return CreateQuestion(
                questionNumber,
                questionTypeId,
                questionText,
                data,
                correctAnswer);
        }

        private GeneratedQuestion GeneratePersonalWritingQuestion(int questionNumber,int questionTypeId,string questionTypeCode,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
                throw new ArgumentNullException(nameof(usedGameCombinations));

            questionTypeCode = (questionTypeCode ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!PersonalWritingDifficultyConfig.DifficultySettings.TryGetValue(
                    levelId, out var levelSettings) ||
                !levelSettings.TryGetValue(actualDifficulty, out var settings))
            {
                throw new InvalidOperationException(
                    $"Personal writing settings not found for Level {levelId}, Difficulty {actualDifficulty}.");
            }

            var topicPools = new Dictionary<int, List<string>>
            {
                [1] = new()
        {
            "My daily routine", "My school", "My favourite toy",
            "My hobby", "My best friend", "My favourite food",
            "My birthday", "My favourite game", "My classroom",
            "My favourite colour", "My weekend", "My teacher",
            "My favourite book", "My favourite sport", "My home",
            "My favourite fruit", "My pet", "My morning",
            "My favourite cartoon", "My garden", "My dream",
            "My favourite season", "My favourite festival",
            "My helpful habit", "My happy day"
        },

                [2] = new()
        {
            "My daily activities", "My school day", "My hobbies",
            "My best friend", "My favourite food", "My birthday celebration",
            "My favourite game", "My classroom activities",
            "My favourite book", "My favourite sport",
            "My home and neighbourhood", "My favourite fruit",
            "My pet or favourite animal", "My weekend activities",
            "My favourite cartoon", "My garden", "My dream",
            "My favourite season", "My favourite festival",
            "A helpful thing I do", "A happy memory",
            "My favourite subject", "My school teacher",
            "My favourite place to visit", "My favourite activity"
        },

                [3] = new()
        {
            "A day in my life", "What I enjoy at school",
            "My hobbies and interests", "A friend I admire",
            "A meal I enjoy", "A celebration I remember",
            "A game I love playing", "My school experiences",
            "A book I enjoyed", "A sport I enjoy",
            "My neighbourhood", "A fruit I like",
            "An animal I admire", "How I spend my weekends",
            "A cartoon character I like", "A place I enjoy",
            "My future dream", "My favourite season",
            "A festival I celebrate", "How I help others",
            "A memorable day", "A subject I enjoy",
            "Someone who teaches me", "A place I would visit",
            "An activity I enjoy learning"
        },

                [4] = new()
        {
            "My daily life and responsibilities",
            "How school helps me grow",
            "My interests and personal goals",
            "A friend who inspires me",
            "My favourite meal and why",
            "A celebration that is special to me",
            "An activity that teaches me teamwork",
            "What makes my school special",
            "A book that influenced me",
            "Why I enjoy my favourite sport",
            "What I like about my neighbourhood",
            "My favourite food and its importance",
            "An animal I find fascinating",
            "How I spend my free time",
            "A character I admire",
            "A place that makes me feel happy",
            "My ambitions for the future",
            "Why I enjoy a particular season",
            "A festival and its traditions",
            "Ways I contribute at home",
            "An experience I will never forget",
            "Why a subject interests me",
            "A person who has guided me",
            "A place I hope to visit",
            "A skill I want to develop"
        }
            };

            if (!topicPools.TryGetValue(levelId, out var pool))
                throw new InvalidOperationException(
                    $"Personal writing topic pool not found for Level {levelId}.");

            string title;
            string instruction;
            string guideTitle;
            string questionText;

            switch (questionTypeCode)
            {
                case "WRITE_ABOUT_YOURSELF":
                    title = "Write About Yourself";
                    instruction = "Write about yourself using the prompts.";
                    guideTitle = "Think about";
                    questionText = "Write about yourself.";
                    break;

                case "WRITE_ABOUT_YOUR_FAMILY":
                    title = "Write About Your Family";
                    instruction = "Write about your family and the things you do together.";
                    guideTitle = "Think about";
                    questionText = "Write about your family.";
                    break;

                case "WRITE_ABOUT_YOUR_FAV_ANIMAL":
                    title = "Write About Your Favourite Animal";
                    instruction = "Write about an animal you like.";
                    guideTitle = "Think about";
                    questionText = "Write about your favourite animal.";
                    break;

                case "WRITE_ABOUT_YOUR_FAV_PLACE":
                    title = "Write About Your Favourite Place";
                    instruction = "Describe a place you enjoy visiting.";
                    guideTitle = "Think about";
                    questionText = "Write about your favourite place.";
                    break;

                default:
                    throw new InvalidOperationException(
                        $"Unsupported personal writing question type: {questionTypeCode}");
            }

            // Topic pools are used as activity themes for the first two types.
            // Animal and place writing use dedicated topic lists.
            var dedicatedTopics = new Dictionary<string, List<string>>
            {
                ["WRITE_ABOUT_YOUR_FAV_ANIMAL"] = new()
        {
            "A dog", "A cat", "An elephant", "A lion", "A tiger",
            "A rabbit", "A horse", "A dolphin", "A butterfly", "A parrot",
            "A penguin", "A giraffe", "A panda", "A turtle", "A peacock",
            "A fox", "A bear", "A monkey", "A whale", "A squirrel",
            "A zebra", "An owl", "A kangaroo", "A deer", "A wolf"
        },

                ["WRITE_ABOUT_YOUR_FAV_PLACE"] = new()
        {
            "A park", "A beach", "My school", "My home",
            "A garden", "A zoo", "A library", "A playground",
            "A forest", "A mountain", "A museum", "A farm",
            "A river", "A lake", "A village", "A city",
            "A temple", "A picnic spot", "A sports ground",
            "A friend's house", "A market", "A railway station",
            "A waterfall", "A camping site", "A holiday place"
        }
            };

            var selectedPool = dedicatedTopics.TryGetValue(questionTypeCode, out var dedicatedPool)
                ? dedicatedPool
                : pool;

            var selectedTopics = new List<string>();

            for (int attempt = 0; attempt < 50; attempt++)
            {
                selectedTopics = selectedPool
                    .OrderBy(_ => Random.Shared.Next())
                    .Take(Math.Min(settings.ExerciseCount, selectedPool.Count))
                    .ToList();

                string combination = questionTypeCode + "|" +
                    levelId + "|" + actualDifficulty + "|" +
                    string.Join("|", selectedTopics);

                if (usedGameCombinations.Add(combination))
                    break;

                selectedTopics.Clear();
            }

            if (selectedTopics.Count == 0)
            {
                throw new InvalidOperationException(
                    "Unable to generate a unique personal writing worksheet. " +
                    "All available combinations may have been used.");
            }

            var items = selectedTopics.Select(topic =>
            {
                List<string> prompts;

                switch (questionTypeCode)
                {
                    case "WRITE_ABOUT_YOURSELF":
                        prompts = new List<string>
                {
                    "What is your name and age?",
                    "What do you enjoy doing?",
                    "What is your favourite thing?",
                    "What would you like to learn?"
                };
                        break;

                    case "WRITE_ABOUT_YOUR_FAMILY":
                        prompts = new List<string>
                {
                    "Who are the members of your family?",
                    "What do you enjoy doing together?",
                    "How do your family members help you?",
                    "What makes your family special?"
                };
                        break;

                    case "WRITE_ABOUT_YOUR_FAV_ANIMAL":
                        prompts = new List<string>
                {
                    "What is the animal's name?",
                    "What does it look like?",
                    "What does it eat?",
                    "Where does it live?",
                    "Why do you like it?"
                };
                        break;

                    case "WRITE_ABOUT_YOUR_FAV_PLACE":
                        prompts = new List<string>
                {
                    "What is the name of the place?",
                    "What can you see there?",
                    "What do you do there?",
                    "Who do you visit it with?",
                    "Why do you like this place?"
                };
                        break;

                    default:
                        prompts = new List<string>();
                        break;
                }

                var selectedPrompts = prompts
                    .Take(settings.PromptCount)
                    .ToList();

                var starters = questionTypeCode switch
                {
                    "WRITE_ABOUT_YOURSELF" => new List<string>
            {
                "My name is ______.",
                "I am ______ years old.",
                "I enjoy ______.",
                "I want to learn ______."
            },

                    "WRITE_ABOUT_YOUR_FAMILY" => new List<string>
            {
                "My family has ______.",
                "We enjoy ______ together.",
                "My family helps me ______.",
                "I love my family because ______."
            },

                    "WRITE_ABOUT_YOUR_FAV_ANIMAL" => new List<string>
            {
                "My favourite animal is ______.",
                "It looks ______.",
                "It eats ______.",
                "It lives ______.",
                "I like it because ______."
            },

                    "WRITE_ABOUT_YOUR_FAV_PLACE" => new List<string>
            {
                "My favourite place is ______.",
                "I can see ______ there.",
                "I enjoy ______ there.",
                "I go there with ______.",
                "I like this place because ______."
            },

                    _ => new List<string>()
                };

                return new
                {
                    topic,
                    prompts = selectedPrompts,
                    sentenceStarters = starters.Take(settings.PromptCount).ToList(),
                    writingLines = settings.WritingLines
                };
            }).ToList();

            object data = new
            {
                renderKey = questionTypeCode switch
                {
                    "WRITE_ABOUT_YOURSELF" => "WriteAboutYourself",
                    "WRITE_ABOUT_YOUR_FAMILY" => "WriteAboutYourFamily",
                    "WRITE_ABOUT_YOUR_FAV_ANIMAL" => "WriteAboutYourFavAnimal",
                    "WRITE_ABOUT_YOUR_FAV_PLACE" => "WriteAboutYourFavPlace",
                    _ => string.Empty
                },
                title,
                instruction,
                guideTitle,
                showGuide = settings.ShowGuide,
                items
            };

            string correctAnswer = string.Join(
                " | ",
                selectedTopics);

            return CreateQuestion(questionNumber,questionTypeId,questionText,data,correctAnswer);
        }

        private GeneratedQuestion GenerateFunctionalWritingQuestion(int questionNumber,int questionTypeId,string questionTypeCode,int levelId,int difficultyId,HashSet<string> usedGameCombinations)
        {
            if (usedGameCombinations == null)
            {
                usedGameCombinations = new HashSet<string>();
            }

            string code = (questionTypeCode ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            int actualDifficulty = ResolveDifficulty(difficultyId);

            if (!FunctionalWritingDifficultyConfig.DifficultySettings
                .TryGetValue(levelId, out var levelSettings))
            {
                throw new ArgumentException("Invalid levelId.");
            }

            if (!levelSettings.TryGetValue(actualDifficulty, out var settings))
            {
                throw new ArgumentException("Invalid difficultyId.");
            }

            var activities = new List<Dictionary<string, object>>();

            // ---------------------------------------------------------
            // GREETING CARD ACTIVITIES
            // ---------------------------------------------------------
            if (code == "WRITE_GREETING_CARD")
            {
                activities = new List<Dictionary<string, object>>
        {
            new()
            {
                ["topic"] = "Birthday",
                ["recipient"] = "your friend",
                ["purpose"] = "Wish your friend a happy birthday.",
                ["prompts"] = new List<string>
                {
                    "Who is the card for?",
                    "What do you wish them?",
                    "Write a happy message."
                },
                ["starters"] = new List<string>
                {
                    "Dear ______,",
                    "Happy birthday!",
                    "I hope you ______."
                }
            },
            new()
            {
                ["topic"] = "Thank You",
                ["recipient"] = "someone who helped you",
                ["purpose"] = "Write a thank-you card.",
                ["prompts"] = new List<string>
                {
                    "Who helped you?",
                    "What did they do?",
                    "Why are you thankful?"
                },
                ["starters"] = new List<string>
                {
                    "Dear ______,",
                    "Thank you for ______.",
                    "I am happy because ______."
                }
            },
            new()
            {
                ["topic"] = "Get Well Soon",
                ["recipient"] = "a sick friend",
                ["purpose"] = "Write a card wishing your friend good health.",
                ["prompts"] = new List<string>
                {
                    "Who is feeling sick?",
                    "What do you wish them?",
                    "What would you like them to do?"
                },
                ["starters"] = new List<string>
                {
                    "Dear ______,",
                    "I hope you feel ______.",
                    "Please get well soon!"
                }
            },
            new()
            {
                ["topic"] = "Congratulations",
                ["recipient"] = "someone who achieved something",
                ["purpose"] = "Write a congratulation card.",
                ["prompts"] = new List<string>
                {
                    "Who achieved something?",
                    "What did they achieve?",
                    "How do you feel?"
                },
                ["starters"] = new List<string>
                {
                    "Dear ______,",
                    "Congratulations on ______!",
                    "I am proud of you."
                }
            },
            new()
            {
                ["topic"] = "Festival Wishes",
                ["recipient"] = "your friend",
                ["purpose"] = "Write a festive greeting card.",
                ["prompts"] = new List<string>
                {
                    "Which festival are you celebrating?",
                    "Who is receiving your card?",
                    "What wishes will you share?"
                },
                ["starters"] = new List<string>
                {
                    "Dear ______,",
                    "Happy ______!",
                    "May you have ______."
                }
            },
            new()
            {
                ["topic"] = "Good Luck",
                ["recipient"] = "a friend before an important event",
                ["purpose"] = "Write a card wishing your friend good luck.",
                ["prompts"] = new List<string>
                {
                    "What is your friend doing?",
                    "Why do they need good luck?",
                    "What would you wish them?"
                },
                ["starters"] = new List<string>
                {
                    "Dear ______,",
                    "Good luck with ______!",
                    "I know you can ______."
                }
            },
            new()
            {
                ["topic"] = "Welcome",
                ["recipient"] = "a new friend",
                ["purpose"] = "Write a welcome card.",
                ["prompts"] = new List<string>
                {
                    "Who is joining you?",
                    "Where are they joining?",
                    "How will you make them feel welcome?"
                },
                ["starters"] = new List<string>
                {
                    "Dear ______,",
                    "Welcome to ______!",
                    "I hope you enjoy ______."
                }
            },
            new()
            {
                ["topic"] = "Thank Your Teacher",
                ["recipient"] = "your teacher",
                ["purpose"] = "Write a card to thank your teacher.",
                ["prompts"] = new List<string>
                {
                    "What does your teacher teach you?",
                    "What do you like about your teacher?",
                    "What would you like to say?"
                },
                ["starters"] = new List<string>
                {
                    "Dear Teacher,",
                    "Thank you for ______.",
                    "You are a ______ teacher."
                }
            }
        };
            }

            // ---------------------------------------------------------
            // SIMPLE INVITATION ACTIVITIES
            // ---------------------------------------------------------
            else if (code == "WRITE_SIMPLE_INVITATION")
            {
                activities = new List<Dictionary<string, object>>
        {
            new()
            {
                ["topic"] = "Birthday Party",
                ["event"] = "Birthday Party",
                ["prompts"] = new List<string>
                {
                    "What is the event?",
                    "When is the party?",
                    "Where will it be?",
                    "Who is invited?"
                },
                ["starters"] = new List<string>
                {
                    "You are invited to ______.",
                    "Date: ______",
                    "Time: ______",
                    "Place: ______"
                }
            },
            new()
            {
                ["topic"] = "Picnic",
                ["event"] = "School Picnic",
                ["prompts"] = new List<string>
                {
                    "Where is the picnic?",
                    "When will you go?",
                    "What will you do?",
                    "Who is invited?"
                },
                ["starters"] = new List<string>
                {
                    "Join us for a ______.",
                    "Date: ______",
                    "Place: ______",
                    "We will enjoy ______."
                }
            },
            new()
            {
                ["topic"] = "Playdate",
                ["event"] = "Playdate",
                ["prompts"] = new List<string>
                {
                    "Who are you inviting?",
                    "When will you play?",
                    "Where will you meet?",
                    "What will you play?"
                },
                ["starters"] = new List<string>
                {
                    "Please come to ______.",
                    "Date: ______",
                    "Time: ______",
                    "We will play ______."
                }
            },
            new()
            {
                ["topic"] = "School Celebration",
                ["event"] = "School Celebration",
                ["prompts"] = new List<string>
                {
                    "What is the celebration?",
                    "When is it?",
                    "Where is it?",
                    "Who can attend?"
                },
                ["starters"] = new List<string>
                {
                    "You are invited to ______.",
                    "Date: ______",
                    "Place: ______",
                    "Come and enjoy ______."
                }
            },
            new()
            {
                ["topic"] = "Sports Day",
                ["event"] = "Sports Day",
                ["prompts"] = new List<string>
                {
                    "What is the event?",
                    "When is Sports Day?",
                    "Where will it be?",
                    "What activities will happen?"
                },
                ["starters"] = new List<string>
                {
                    "Join us for ______.",
                    "Date: ______",
                    "Place: ______",
                    "Enjoy watching ______."
                }
            },
            new()
            {
                ["topic"] = "Art Exhibition",
                ["event"] = "Art Exhibition",
                ["prompts"] = new List<string>
                {
                    "What will be displayed?",
                    "When can people visit?",
                    "Where is the exhibition?",
                    "Who is invited?"
                },
                ["starters"] = new List<string>
                {
                    "You are invited to ______.",
                    "Date: ______",
                    "Time: ______",
                    "Come and see ______."
                }
            },
            new()
            {
                ["topic"] = "Family Gathering",
                ["event"] = "Family Gathering",
                ["prompts"] = new List<string>
                {
                    "What is the gathering?",
                    "When will it happen?",
                    "Where will everyone meet?",
                    "What will you do together?"
                },
                ["starters"] = new List<string>
                {
                    "Please join us for ______.",
                    "Date: ______",
                    "Place: ______",
                    "We will enjoy ______."
                }
            },
            new()
            {
                ["topic"] = "Class Party",
                ["event"] = "Class Party",
                ["prompts"] = new List<string>
                {
                    "What is the party for?",
                    "When will it be?",
                    "Where will it happen?",
                    "What will you bring?"
                },
                ["starters"] = new List<string>
                {
                    "Come to our ______.",
                    "Date: ______",
                    "Time: ______",
                    "Please bring ______."
                }
            }
        };
            }

            // ---------------------------------------------------------
            // SHORT MESSAGE ACTIVITIES
            // ---------------------------------------------------------
            else if (code == "WRITE_SHORT_MESSAGE")
            {
                activities = new List<Dictionary<string, object>>
        {
            new()
            {
                ["topic"] = "Tell your friend you are late",
                ["prompts"] = new List<string>
                {
                    "Who will receive the message?",
                    "Why are you late?",
                    "When will you arrive?"
                },
                ["starters"] = new List<string>
                {
                    "Hi ______,",
                    "I am late because ______.",
                    "I will arrive ______."
                }
            },
            new()
            {
                ["topic"] = "Tell your mother you are at school",
                ["prompts"] = new List<string>
                {
                    "Who is receiving the message?",
                    "Where are you?",
                    "What do you want to tell them?"
                },
                ["starters"] = new List<string>
                {
                    "Dear Mom,",
                    "I am at ______.",
                    "I will ______."
                }
            },
            new()
            {
                ["topic"] = "Ask a friend to bring a book",
                ["prompts"] = new List<string>
                {
                    "Who will receive the message?",
                    "Which book do you need?",
                    "Why do you need it?"
                },
                ["starters"] = new List<string>
                {
                    "Hi ______,",
                    "Please bring ______.",
                    "I need it for ______."
                }
            },
            new()
            {
                ["topic"] = "Tell your friend you cannot play",
                ["prompts"] = new List<string>
                {
                    "Who are you writing to?",
                    "Why can't you play?",
                    "When can you play?"
                },
                ["starters"] = new List<string>
                {
                    "Hi ______,",
                    "I cannot play today because ______.",
                    "Let's play ______."
                }
            },
            new()
            {
                ["topic"] = "Tell your parent about homework",
                ["prompts"] = new List<string>
                {
                    "What homework did you receive?",
                    "When will you finish?",
                    "What do you want to tell your parent?"
                },
                ["starters"] = new List<string>
                {
                    "Dear ______,",
                    "I have ______ homework.",
                    "I will finish it ______."
                }
            },
            new()
            {
                ["topic"] = "Say thank you for a gift",
                ["prompts"] = new List<string>
                {
                    "Who gave you the gift?",
                    "What was the gift?",
                    "How do you feel?"
                },
                ["starters"] = new List<string>
                {
                    "Hi ______,",
                    "Thank you for ______.",
                    "I really like ______."
                }
            },
            new()
            {
                ["topic"] = "Tell your friend to meet you",
                ["prompts"] = new List<string>
                {
                    "Where will you meet?",
                    "When will you meet?",
                    "What will you do?"
                },
                ["starters"] = new List<string>
                {
                    "Hi ______,",
                    "Let's meet at ______.",
                    "We can ______."
                }
            },
            new()
            {
                ["topic"] = "Tell someone you found something",
                ["prompts"] = new List<string>
                {
                    "What did you find?",
                    "Where did you find it?",
                    "Who should know about it?"
                },
                ["starters"] = new List<string>
                {
                    "Hello ______,",
                    "I found ______.",
                    "It is at ______."
                }
            }
        };
            }

            // ---------------------------------------------------------
            // DAILY ROUTINE ACTIVITIES
            // ---------------------------------------------------------
            else if (code == "WRITE_FEW_LINE_ABOUT_DAILY_ROUTINE")
            {
                activities = new List<Dictionary<string, object>>
        {
            new()
            {
                ["topic"] = "Morning Routine",
                ["prompts"] = new List<string>
                {
                    "When do you wake up?",
                    "What do you do first?",
                    "What do you eat?",
                    "When do you leave for school?"
                },
                ["starters"] = new List<string>
                {
                    "I wake up at ______.",
                    "First, I ______.",
                    "Then, I ______.",
                    "I go to school ______."
                }
            },
            new()
            {
                ["topic"] = "After School",
                ["prompts"] = new List<string>
                {
                    "When do you come home?",
                    "What do you eat?",
                    "When do you do homework?",
                    "What do you do after homework?"
                },
                ["starters"] = new List<string>
                {
                    "I come home ______.",
                    "I eat ______.",
                    "I do my homework ______.",
                    "After that, I ______."
                }
            },
            new()
            {
                ["topic"] = "Evening Routine",
                ["prompts"] = new List<string>
                {
                    "What do you do in the evening?",
                    "Do you play?",
                    "When do you eat dinner?",
                    "What do you do before bed?"
                },
                ["starters"] = new List<string>
                {
                    "In the evening, I ______.",
                    "I play ______.",
                    "I eat dinner ______.",
                    "Before bed, I ______."
                }
            },
            new()
            {
                ["topic"] = "Getting Ready for School",
                ["prompts"] = new List<string>
                {
                    "What do you wear?",
                    "What do you pack?",
                    "What do you eat?",
                    "How do you go to school?"
                },
                ["starters"] = new List<string>
                {
                    "I wear ______.",
                    "I pack ______.",
                    "I eat ______.",
                    "I go to school by ______."
                }
            },
            new()
            {
                ["topic"] = "Weekend Routine",
                ["prompts"] = new List<string>
                {
                    "When do you wake up?",
                    "What do you do in the morning?",
                    "What do you do in the afternoon?",
                    "What do you do in the evening?"
                },
                ["starters"] = new List<string>
                {
                    "On weekends, I ______.",
                    "In the morning, I ______.",
                    "In the afternoon, I ______.",
                    "In the evening, I ______."
                }
            },
            new()
            {
                ["topic"] = "Bedtime Routine",
                ["prompts"] = new List<string>
                {
                    "When do you go to bed?",
                    "What do you do before bed?",
                    "Do you brush your teeth?",
                    "What do you wear to bed?"
                },
                ["starters"] = new List<string>
                {
                    "I go to bed ______.",
                    "Before bed, I ______.",
                    "I brush my teeth ______.",
                    "I wear ______."
                }
            },
            new()
            {
                ["topic"] = "Healthy Daily Routine",
                ["prompts"] = new List<string>
                {
                    "What healthy food do you eat?",
                    "How do you exercise?",
                    "How much water do you drink?",
                    "When do you sleep?"
                },
                ["starters"] = new List<string>
                {
                    "I eat ______.",
                    "I exercise by ______.",
                    "I drink ______.",
                    "I sleep ______."
                }
            },
            new()
            {
                ["topic"] = "My School Day",
                ["prompts"] = new List<string>
                {
                    "When do you reach school?",
                    "What do you learn?",
                    "When do you eat lunch?",
                    "When do you return home?"
                },
                ["starters"] = new List<string>
                {
                    "I reach school ______.",
                    "I learn ______.",
                    "I eat lunch ______.",
                    "I return home ______."
                }
            }
        };
            }
            else
            {
                throw new ArgumentException("Unsupported functional writing question type.");
            }

            // ---------------------------------------------------------
            // SELECT UNIQUE ACTIVITIES
            // ---------------------------------------------------------
            // ---------------------------------------------------------
            // SELECT UNIQUE ACTIVITIES
            // ---------------------------------------------------------
            var selectedActivities = new List<Dictionary<string, object>>();

            var availableActivities = activities
                .OrderBy(x => Random.Shared.Next())
                .ToList();

            if (settings.ExerciseCount > availableActivities.Count)
            {
                throw new InvalidOperationException(
                    $"Not enough functional writing activities. " +
                    $"Required: {settings.ExerciseCount}, Available: {availableActivities.Count}.");
            }

            selectedActivities = availableActivities
                .Take(settings.ExerciseCount)
                .ToList();

            // ---------------------------------------------------------
            // PREPARE ITEMS
            // ---------------------------------------------------------
            var items = new List<Dictionary<string, object>>();

            foreach (var activity in selectedActivities)
            {
                var prompts = activity["prompts"] as List<string> ?? new List<string>();

                var starters = activity["starters"] as List<string> ?? new List<string>();

                items.Add(new Dictionary<string, object>
                {
                    ["topic"] = activity["topic"],
                    ["recipient"] = activity.ContainsKey("recipient")
                        ? activity["recipient"]
                        : "",
                    ["purpose"] = activity.ContainsKey("purpose")
                        ? activity["purpose"]
                        : "",
                    ["event"] = activity.ContainsKey("event")
                        ? activity["event"]
                        : "",
                    ["prompts"] = prompts.Take(settings.PromptCount).ToList(),
                    ["sentenceStarters"] = settings.ShowGuide
                        ? starters.Take(settings.PromptCount).ToList()
                        : new List<string>(),
                    ["writingLines"] = settings.WritingLines
                });
            }

            // ---------------------------------------------------------
            // TITLE AND INSTRUCTION
            // ---------------------------------------------------------
            string title;
            string instruction;

            switch (code)
            {
                case "WRITE_GREETING_CARD":
                    title = "Write a Greeting Card";
                    instruction = "Write a thoughtful greeting card using the given ideas.";
                    break;

                case "WRITE_SIMPLE_INVITATION":
                    title = "Write a Simple Invitation";
                    instruction = "Write an invitation using the event details and ideas.";
                    break;

                case "WRITE_SHORT_MESSAGE":
                    title = "Write a Short Message";
                    instruction = "Write a short and clear message for the given situation.";
                    break;

                case "WRITE_FEW_LINE_ABOUT_DAILY_ROUTINE":
                    title = "Write About Your Daily Routine";
                    instruction = "Write a few sentences about your daily routine.";
                    break;

                default:
                    title = "Functional Writing";
                    instruction = "Complete the writing activities.";
                    break;
            }

            var data = new Dictionary<string, object>
            {
                ["rendererKey"] = code switch
                {
                    "WRITE_GREETING_CARD" => "WriteGreetingCard",
                    "WRITE_SIMPLE_INVITATION" => "WriteSimpleInvitation",
                    "WRITE_SHORT_MESSAGE" => "WriteShortMessage",
                    "WRITE_FEW_LINE_ABOUT_DAILY_ROUTINE" =>
                        "WriteFewLinesAboutDailyRoutine",
                    _ => "FunctionalWriting"
                },
                ["title"] = title,
                ["instruction"] = instruction,
                ["showGuide"] = settings.ShowGuide,
                ["isMixed"] = settings.IsMixed,
                ["items"] = items
            };

            string referenceAnswer = string.Join(
                " | ",
                selectedActivities.Select(x => x["topic"].ToString()));

            return CreateQuestion(questionNumber,questionTypeId,title,data, referenceAnswer);
        }
    }

}
