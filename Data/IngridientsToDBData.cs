namespace cook_back.Data
{
    public class IngridientsToDBData
    {
        public List<string> SpicesAndHerbs { get; set; } = [
            "Salt", "Pepper", "Garlic", "Onion", "Paprika", "Cumin", "Coriander", "Turmeric", "Cinnamon", "Nutmeg",
            "Clove", "Cardamom", "Ginger", "Oregano", "Basil", "Thyme", "Rosemary", "Parsley", "Dill",
            "Mint", "Bay Leaf", "Sage", "Marjoram", "Tarragon", "Curry Powder", "Mustard Seed", "Fenugreek", "Anise", "Allspice",
            "Cayenne", "Fennel", "Caraway", "Celery Seed", "Chili Flakes", "Garlic Salt", "Herbes de Provence", "Lemongrass", "Sumac", "Saffron",
            "White Pepper", "Black Peppercorn", "Smoked Paprika", "Cumin Seed", "Coriander Seed", "Chili Powder", "Ground Ginger", "Vanilla", "Za'atar", "Curry Leaf"
        ];

        public List<string> Meats = [
            "Beef", "Pork", "Chicken", "Turkey", "Lamb", "Duck", "Goose", "Veal", "Rabbit", "Goat",
            "Bacon", "Ham", "Sausage", "Venison", "Pheasant", "Quail", "Kangaroo", "Buffalo", "Wild Boar", "Mutton"
        ];

        public List<string> FishAndSeafood = [
            "Beef", "Pork", "Chicken", "Turkey", "Lamb", "Duck", "Goose", "Veal", "Rabbit", "Goat",
            "Bacon", "Ham", "Sausage", "Venison", "Pheasant", "Quail", "Kangaroo", "Buffalo", "Wild Boar", "Mutton"
        ];

        public List<string> Vegetables { get; set; } = [
            "Tomato", "Cucumber", "Carrot", "Potato", "Onion", "Bell Pepper", "Broccoli", "Cauliflower", "Spinach",
            "Lettuce", "Kale", "Cabbage", "Zucchini", "Eggplant", "Pea", "Bean", "Corn", "Celery", "Radish",
            "Beetroot", "Leek", "Asparagus", "Artichoke", "Mushroom", "Pumpkin", "Squash", "Sweet Potato", "Turnip", "Parsnip",
            "Brussels Sprout", "Chili Pepper", "Green Bean", "Okra", "Fennel", "Chard", "Bok Choy", "Collard", "Mustard Green", "Endive",
            "Rutabaga", "Celeriac", "Scallion", "Shallot", "Horseradish", "Ginger Root", "Garlic Scape", "Watercress", "Arugula", "Spinach Leaf",
            "Yam", "Plantain", "Jerusalem Artichoke", "Radicchio", "Snap Pea", "Snow Pea", "Bamboo Shoot", "Bean Sprout", "Chayote", "Lotus Root",
            "Daikon", "Seaweed", "Turnip Green", "Napa Cabbage", "Leek Green", "Sweet Corn", "Green Onion", "Purple Cabbage", "White Cabbage", "Red Pepper",
            "Green Pepper", "Yellow Pepper", "Cherry Tomato", "Roma Tomato", "Baby Carrot", "Mini Potato", "Button Mushroom", "Portobello", "Oyster Mushroom", "Enoki",
            "Spinach Stem", "Sorrel", "Kohlrabi", "Broccolini", "Swiss Chard", "Radish Leaf", "Cucumber Pickle", "Garden Pea", "Pea Shoot", "Chicory",
            "Sweet Onion", "Spring Onion", "Savoy Cabbage", "Chinese Cabbage", "Turnip Root", "Pumpkin Flesh", "Zucchini Flower", "Okra Pod", "Celery Root", "Beet Leaf"
        ];
        public List<string> Fruits { get; set; } = [
            "Apple", "Banana", "Orange", "Lemon", "Lime", "Grape", "Pear", "Peach", "Plum", "Cherry",
            "Strawberry", "Raspberry", "Blueberry", "Blackberry", "Watermelon", "Melon", "Pineapple", "Mango", "Papaya", "Kiwi",
            "Passion Fruit", "Guava", "Pomegranate", "Coconut", "Fig", "Date", "Apricot", "Nectarine", "Tangerine", "Clementine",
            "Grapefruit", "Mandarin", "Lychee", "Dragon Fruit", "Starfruit", "Cranberry", "Gooseberry", "Mulberry", "Persimmon", "Quince",
            "Avocado", "Olive", "Currant", "Boysenberry", "Jackfruit", "Durian", "Soursop", "Tamarind", "Custard Apple", "Elderberry"
        ];

        public List<string> Data { get; set; } =
            [
             // 🥩 Meats
    "Beef","Pork","Chicken","Turkey","Lamb","Duck","Goose","Veal","Rabbit","Goat",
    "Bacon","Ham","Sausage","Venison","Pheasant","Quail","Kangaroo","Buffalo","Wild Boar","Mutton",
    "Salami","Prosciutto","Chorizo","Mortadella","Tripe","Liver","Heart","Kidney","Tongue","Brisket",
    "Ribs","Ground Beef","Ground Pork","Ground Chicken","Ground Turkey","Chicken Wings","Chicken Thighs","Chicken Drumsticks","Chicken Breast","Turkey Breast",
    "Turkey Legs","Duck Breast","Duck Legs","Lamb Chops","Lamb Shoulder","Veal Cutlets","Veal Shanks","Rabbit Leg","Rabbit Loin","Goose Breast",
    "Goose Leg","Buffalo Steak","Venison Steak","Pheasant Breast","Quail Egg","Wild Boar Sausage","Lamb Mince","Pork Belly","Pork Loin","Pork Shoulder",
    "Bacon Rashers","Ham Hock","Beef Steak","Beef Ribs","Beef Mince","Turkey Sausage","Oxtail","Lamb Neck","Rabbit Stew","Goat Curry",

    // 🥦 Vegetables
    "Potato","Tomato","Carrot","Onion","Bell Pepper","Spinach","Lettuce","Cabbage","Broccoli","Cauliflower",
    "Zucchini","Eggplant","Cucumber","Pea","Corn","Celery","Radish","Beetroot","Leek","Asparagus",
    "Artichoke","Mushroom","Pumpkin","Sweet Potato","Turnip","Parsnip","Brussels Sprout","Kale","Chard","Collard Greens",
    "Bok Choy","Okra","Fennel","Endive","Rutabaga","Scallion","Shallot","Horseradish","Watercress","Arugula",
    "Baby Spinach","Cherry Tomato","Mini Carrot","Green Bean","Snow Pea","Sugar Snap Pea","Edamame","Daikon","Lotus Root","Bamboo Shoot",
    "Chayote","Seaweed","Celeriac","Pumpkin Flesh","Zucchini Flower","Beet Leaf","Spinach Stem","Sorrel","Kohlrabi","Broccolini",
    "Chinese Cabbage","Turnip Green","Sweet Corn","Purple Cabbage","Green Cabbage","Yellow Pepper","Red Pepper","White Cabbage","Garden Pea","Pea Shoot",
    "Okra Pod","Celery Root","Chicory","Romaine Lettuce","Endive Leaf","Water Spinach","Mustard Green","Turnip Root","Pumpkin Seed","Tomatillo",

    // 🐟 Fish & Seafood
    "Salmon","Tuna","Cod","Haddock","Mackerel","Sardine","Trout","Halibut","Snapper","Sea Bass",
    "Tilapia","Catfish","Anchovy","Herring","Grouper","Pollock","Flounder","Swordfish","Perch","Bass",
    "Shrimp","Prawn","Lobster","Crab","Crayfish","Clam","Mussel","Oyster","Scallop","Squid",
    "Octopus","Calamari","Cuttlefish","Sea Urchin","Abalone","Snail","Conch","Langoustine","Crab Stick","Imitation Crab",
    "Smoked Salmon","Pickled Herring","King Crab","Snow Crab","Blue Crab","Rock Lobster","Squid Tube","Octopus Tentacle","Mussels in Shell","Clam Chowder",

    // 🍎 Fruits
    "Apple","Banana","Orange","Lemon","Lime","Grape","Pear","Peach","Plum","Cherry",
    "Strawberry","Raspberry","Blueberry","Blackberry","Watermelon","Melon","Pineapple","Mango","Papaya","Kiwi",
    "Passion Fruit","Guava","Pomegranate","Coconut","Fig","Date","Apricot","Nectarine","Tangerine","Clementine",
    "Grapefruit","Mandarin","Lychee","Dragon Fruit","Starfruit","Cranberry","Gooseberry","Mulberry","Persimmon","Quince",
    "Avocado","Olive","Currant","Boysenberry","Jackfruit","Durian","Soursop","Tamarind","Custard Apple","Elderberry",
    "Longan","Rambutan","Mangosteen","Pomelo","Cantaloupe","Honeydew","Ugli Fruit","Prickly Pear","Miracle Fruit","Salak",

    // 🌿 Herbs & Spices
    "Salt","Black Pepper","Paprika","Cumin","Coriander","Turmeric","Cinnamon","Nutmeg","Clove","Cardamom",
    "Ginger","Oregano","Basil","Thyme","Rosemary","Parsley","Dill","Mint","Bay Leaf","Sage",
    "Marjoram","Tarragon","Curry Powder","Mustard Seed","Fenugreek","Anise","Allspice","Cayenne","Fennel","Caraway",
    "Celery Seed","Chili Flakes","Herbes de Provence","Lemongrass","Sumac","Saffron","Vanilla","Za'atar","Curry Leaf","Galangal",
    "Kaffir Lime Leaf","Mace","Star Anise","Clove Powder","Cinnamon Stick","Bay Leaf Powder","Rosemary Leaf","Thyme Leaf","Basil Leaf","Marjoram Leaf",
    "Sage Leaf","Turmeric Root","Black Sesame","White Sesame","Paprika Sweet","Paprika Hot","Garlic Powder","Onion Powder","Fennel Seed","Mustard Powder",
    "Cardamom Pod","Curry Paste","Lemongrass Powder","Sumac Ground","Saffron Thread","Chili Paste","Horseradish Root","Tamarind Paste"
            ];

    }
}
