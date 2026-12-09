
"use client";

import React, { useEffect, useMemo, useState } from "react";
import "./brain-challenges.css";

type Difficulty = "Easy" | "Medium" | "Hard";

type GameId =
  | "memory"
  | "number"
  | "scramble"
  | "odd-one-out"
  | "pattern"
  | "maths"
  | "logic"
  | "picture";

type Question = {
  question: string;
  options: string[];
  answer: string;
  hint: string;
  explanation: string;
};

type Game = {
  id: GameId;
  title: string;
  description: string;
  icon: string;
  category: string;
  color: string;
  estimatedMinutes: number;
};

type GameProgress = {
  attempts: number;
  correct: number;
  totalAnswered: number;
  stars: number;
  bestScore: number;
  recentResults: boolean[];
  difficulty: Difficulty;
};

type ChildProgress = {
  childName: string;
  totalGames: number;
  totalStars: number;
  currentStreak: number;
  lastPlayedDate: string;
  games: Partial<Record<GameId, GameProgress>>;
  completedDates: string[];
};

type BrainChallengesProps = {
  childId: string;
  childName?: string;
};

const GAMES: Game[] = [
  {
    id: "memory",
    title: "Memory Match",
    description: "Remember the pictures and find matching pairs.",
    icon: "🧠",
    category: "Memory",
    color: "memory",
    estimatedMinutes: 3,
  },
  {
    id: "number",
    title: "Number Puzzle",
    description: "Solve number challenges and discover the answer.",
    icon: "🔢",
    category: "Number Skills",
    color: "number",
    estimatedMinutes: 4,
  },
  {
    id: "scramble",
    title: "Word Scramble",
    description: "Put mixed-up letters in the correct order.",
    icon: "🔤",
    category: "Word Skills",
    color: "word",
    estimatedMinutes: 4,
  },
  {
    id: "odd-one-out",
    title: "Odd One Out",
    description: "Find the item that does not belong.",
    icon: "🔍",
    category: "Observation",
    color: "observation",
    estimatedMinutes: 3,
  },
  {
    id: "pattern",
    title: "Pattern Master",
    description: "Look carefully and complete the pattern.",
    icon: "🧩",
    category: "Patterns",
    color: "pattern",
    estimatedMinutes: 4,
  },
  {
    id: "maths",
    title: "Quick Maths",
    description: "Use your maths skills to solve quick questions.",
    icon: "➕",
    category: "Maths",
    color: "maths",
    estimatedMinutes: 4,
  },
  {
    id: "logic",
    title: "Logic Puzzles",
    description: "Think carefully and solve clever little puzzles.",
    icon: "💡",
    category: "Logic",
    color: "logic",
    estimatedMinutes: 5,
  },
  {
    id: "picture",
    title: "Picture Detective",
    description: "Use visual clues to find the right answer.",
    icon: "🕵️",
    category: "Visual Thinking",
    color: "picture",
    estimatedMinutes: 3,
  },
];

const DIFFICULTY_ORDER: Difficulty[] = ["Easy", "Medium", "Hard"];

const QUESTION_BANK: Record<
  Exclude<GameId, "memory">,
  Record<Difficulty, Question[]>
> = {
  number: {
    Easy: [
      {
        question: "What number comes after 8?",
        options: ["7", "9", "10", "6"],
        answer: "9",
        hint: "Count one step forward from 8.",
        explanation: "The number after 8 is 9.",
      },
      {
        question: "Which number is the biggest?",
        options: ["3", "8", "5", "2"],
        answer: "8",
        hint: "Compare the numbers.",
        explanation: "8 is greater than 3, 5 and 2.",
      },
      {
        question: "What is 5 + 2?",
        options: ["6", "7", "8", "9"],
        answer: "7",
        hint: "Start at 5 and count two more.",
        explanation: "5 + 2 = 7.",
      },
    ],
    Medium: [
      {
        question: "What number is missing? 12, 14, 16, __",
        options: ["17", "18", "20", "19"],
        answer: "18",
        hint: "The numbers increase by 2.",
        explanation: "The pattern is 12, 14, 16, 18.",
      },
      {
        question: "What is 30 - 12?",
        options: ["16", "18", "20", "22"],
        answer: "18",
        hint: "Subtract 10 first, then 2.",
        explanation: "30 - 12 = 18.",
      },
      {
        question: "Which number is even?",
        options: ["13", "17", "24", "31"],
        answer: "24",
        hint: "Even numbers can be divided by 2.",
        explanation: "24 is divisible by 2.",
      },
    ],
    Hard: [
      {
        question: "What is the next number? 3, 6, 12, 24, __",
        options: ["36", "42", "48", "30"],
        answer: "48",
        hint: "Each number is multiplied by 2.",
        explanation: "24 × 2 = 48.",
      },
      {
        question: "What is 125 + 75?",
        options: ["190", "200", "210", "220"],
        answer: "200",
        hint: "Add 100 + 100.",
        explanation: "125 + 75 = 200.",
      },
      {
        question: "I am between 40 and 50. I am divisible by 7. What am I?",
        options: ["42", "44", "46", "48"],
        answer: "42",
        hint: "Try the multiples of 7.",
        explanation: "7 × 6 = 42.",
      },
    ],
  },

  scramble: {
    Easy: [
      {
        question: "Unscramble: TAC",
        options: ["CAT", "ACT", "CAN", "COT"],
        answer: "CAT",
        hint: "It is a pet that says meow.",
        explanation: "TAC becomes CAT.",
      },
      {
        question: "Unscramble: GOD",
        options: ["GOD", "DOG", "DOT", "DIG"],
        answer: "DOG",
        hint: "It is a friendly animal.",
        explanation: "GOD becomes DOG.",
      },
      {
        question: "Unscramble: NUS",
        options: ["SUN", "RUN", "FUN", "BUS"],
        answer: "SUN",
        hint: "It shines in the sky.",
        explanation: "NUS becomes SUN.",
      },
    ],
    Medium: [
      {
        question: "Unscramble: ELAPP",
        options: ["PEAR", "APPLE", "PLACE", "PLATE"],
        answer: "APPLE",
        hint: "It is a fruit.",
        explanation: "ELAPP becomes APPLE.",
      },
      {
        question: "Unscramble: RTAEWH",
        options: ["WATER", "WEATHER", "HEART", "EARTH"],
        answer: "WEATHER",
        hint: "It describes sunshine, rain and wind.",
        explanation: "The correct word is WEATHER.",
      },
      {
        question: "Unscramble: HCSOOL",
        options: ["SCHOOL", "CHOOLS", "CLOSED", "COLOUR"],
        answer: "SCHOOL",
        hint: "A place where children learn.",
        explanation: "HCSOOL becomes SCHOOL.",
      },
    ],
    Hard: [
      {
        question: "Unscramble: TNEPLAE",
        options: ["PLANET", "PLANTER", "PLANETS", "PLATE"],
        answer: "PLANET",
        hint: "Earth is one of these.",
        explanation: "The letters form PLANET.",
      },
      {
        question: "Unscramble: GNIHTKNI",
        options: ["THINKING", "KNITTING", "SINKING", "TINKLING"],
        answer: "THINKING",
        hint: "Your brain does this when solving puzzles.",
        explanation: "The correct word is THINKING.",
      },
      {
        question: "Unscramble: YRABRIL",
        options: ["LIBRARY", "RAILWAY", "BRAVELY", "LARGELY"],
        answer: "LIBRARY",
        hint: "A place full of books.",
        explanation: "YRABRIL becomes LIBRARY.",
      },
    ],
  },

  "odd-one-out": {
    Easy: [
      {
        question: "Which one does not belong?",
        options: ["🍎 Apple", "🍌 Banana", "🥕 Carrot", "🍇 Grapes"],
        answer: "🥕 Carrot",
        hint: "Think about fruits and vegetables.",
        explanation: "Carrot is a vegetable. The others are fruits.",
      },
      {
        question: "Find the odd one out.",
        options: ["🐶 Dog", "🐱 Cat", "🐟 Fish", "🚗 Car"],
        answer: "🚗 Car",
        hint: "Three are living animals.",
        explanation: "A car is not an animal.",
      },
      {
        question: "Which one is different?",
        options: ["🔴 Red", "🔵 Blue", "🟢 Green", "🍕 Pizza"],
        answer: "🍕 Pizza",
        hint: "Three options are colours.",
        explanation: "Pizza is food, not a colour.",
      },
    ],
    Medium: [
      {
        question: "Which one does not belong?",
        options: ["Eagle", "Parrot", "Butterfly", "Sparrow"],
        answer: "Butterfly",
        hint: "Think about which ones are birds.",
        explanation: "A butterfly is an insect. The others are birds.",
      },
      {
        question: "Find the odd one out.",
        options: ["Square", "Triangle", "Circle", "Banana"],
        answer: "Banana",
        hint: "Three options are shapes.",
        explanation: "Banana is a fruit, not a shape.",
      },
      {
        question: "Which one is different?",
        options: ["January", "March", "Monday", "July"],
        answer: "Monday",
        hint: "Three are months.",
        explanation: "Monday is a day of the week.",
      },
    ],
    Hard: [
      {
        question: "Which one does not belong?",
        options: ["Mercury", "Venus", "Moon", "Mars"],
        answer: "Moon",
        hint: "Think about planets.",
        explanation: "The Moon is a natural satellite, not a planet.",
      },
      {
        question: "Find the odd one out.",
        options: ["Kilometre", "Metre", "Centimetre", "Kilogram"],
        answer: "Kilogram",
        hint: "Three measure length.",
        explanation: "Kilogram measures mass.",
      },
      {
        question: "Which one is different?",
        options: ["Whisper", "Shout", "Speak", "Listen"],
        answer: "Listen",
        hint: "Three involve producing your voice.",
        explanation: "Listening means receiving sound, not producing it.",
      },
    ],
  },

  pattern: {
    Easy: [
      {
        question: "Complete the pattern: 🔴 🔵 🔴 🔵 __",
        options: ["🔴", "🔵", "🟢", "🟡"],
        answer: "🔴",
        hint: "The two colours take turns.",
        explanation: "Red and blue alternate, so red comes next.",
      },
      {
        question: "Complete: ⭐ ⭐ 🌙 ⭐ ⭐ __",
        options: ["⭐", "🌙", "☀️", "🌈"],
        answer: "🌙",
        hint: "Look at the repeating group.",
        explanation: "Two stars are followed by a moon.",
      },
      {
        question: "What comes next? 1, 2, 1, 2, __",
        options: ["1", "2", "3", "4"],
        answer: "1",
        hint: "The numbers repeat.",
        explanation: "The pattern repeats 1, 2.",
      },
    ],
    Medium: [
      {
        question: "What comes next? 2, 4, 6, 8, __",
        options: ["9", "10", "11", "12"],
        answer: "10",
        hint: "Add the same number each time.",
        explanation: "The pattern increases by 2.",
      },
      {
        question: "Complete: 🟩 🟩 🟨 🟩 🟩 __",
        options: ["🟩", "🟨", "🟥", "🟦"],
        answer: "🟨",
        hint: "Two green squares, then one yellow.",
        explanation: "The repeating group is green, green, yellow.",
      },
      {
        question: "What comes next? 5, 10, 15, 20, __",
        options: ["22", "25", "30", "35"],
        answer: "25",
        hint: "Count in fives.",
        explanation: "20 + 5 = 25.",
      },
    ],
    Hard: [
      {
        question: "Complete: 1, 4, 9, 16, __",
        options: ["20", "24", "25", "36"],
        answer: "25",
        hint: "These are square numbers.",
        explanation: "The sequence is 1², 2², 3², 4², 5².",
      },
      {
        question: "What comes next? 2, 6, 18, 54, __",
        options: ["108", "124", "162", "216"],
        answer: "162",
        hint: "Multiply by 3 each time.",
        explanation: "54 × 3 = 162.",
      },
      {
        question: "Complete: 100, 90, 75, 55, __",
        options: ["40", "35", "30", "25"],
        answer: "30",
        hint: "Subtract 10, then 15, then 20.",
        explanation: "The next subtraction is 25, giving 30.",
      },
    ],
  },

  maths: {
    Easy: [
      {
        question: "What is 4 + 3?",
        options: ["5", "6", "7", "8"],
        answer: "7",
        hint: "Count three more after 4.",
        explanation: "4 + 3 = 7.",
      },
      {
        question: "What is 9 - 5?",
        options: ["3", "4", "5", "6"],
        answer: "4",
        hint: "Count backwards five steps from 9.",
        explanation: "9 - 5 = 4.",
      },
      {
        question: "How many sides does a triangle have?",
        options: ["2", "3", "4", "5"],
        answer: "3",
        hint: "Think of a three-cornered shape.",
        explanation: "A triangle has 3 sides.",
      },
    ],
    Medium: [
      {
        question: "What is 8 × 4?",
        options: ["24", "28", "32", "36"],
        answer: "32",
        hint: "Add 8 four times.",
        explanation: "8 × 4 = 32.",
      },
      {
        question: "What is 72 ÷ 8?",
        options: ["7", "8", "9", "10"],
        answer: "9",
        hint: "What number multiplied by 8 gives 72?",
        explanation: "72 ÷ 8 = 9.",
      },
      {
        question: "A box has 15 pencils. You add 8 more. How many now?",
        options: ["21", "22", "23", "24"],
        answer: "23",
        hint: "Add 15 and 8.",
        explanation: "15 + 8 = 23 pencils.",
      },
    ],
    Hard: [
      {
        question: "What is 125 ÷ 5?",
        options: ["20", "25", "30", "35"],
        answer: "25",
        hint: "5 × 25 = ?",
        explanation: "125 ÷ 5 = 25.",
      },
      {
        question: "What is 18 × 12?",
        options: ["206", "216", "226", "236"],
        answer: "216",
        hint: "Calculate 18 × 10 and 18 × 2.",
        explanation: "180 + 36 = 216.",
      },
      {
        question: "A book costs ₹45. What is the cost of 4 books?",
        options: ["₹160", "₹170", "₹180", "₹190"],
        answer: "₹180",
        hint: "Multiply 45 by 4.",
        explanation: "45 × 4 = ₹180.",
      },
    ],
  },

  logic: {
    Easy: [
      {
        question: "Riya has 2 apples. Her friend gives her 1 more. How many?",
        options: ["2", "3", "4", "5"],
        answer: "3",
        hint: "Add one more apple.",
        explanation: "2 + 1 = 3 apples.",
      },
      {
        question: "Which animal usually wakes up with a cock-a-doodle-doo?",
        options: ["Cow", "Rooster", "Dog", "Sheep"],
        answer: "Rooster",
        hint: "Think of a farm animal.",
        explanation: "A rooster is known for crowing.",
      },
      {
        question: "You have one pair of shoes. How many shoes is that?",
        options: ["1", "2", "3", "4"],
        answer: "2",
        hint: "A pair means two.",
        explanation: "One pair contains 2 shoes.",
      },
    ],
    Medium: [
      {
        question: "A bus has 10 people. 3 get off and 2 get on. How many now?",
        options: ["7", "8", "9", "10"],
        answer: "9",
        hint: "Subtract 3, then add 2.",
        explanation: "10 - 3 + 2 = 9.",
      },
      {
        question: "If today is Tuesday, what day will it be in 2 days?",
        options: ["Wednesday", "Thursday", "Friday", "Saturday"],
        answer: "Thursday",
        hint: "Count two days forward.",
        explanation: "Wednesday is one day later, Thursday is two.",
      },
      {
        question: "Mina is taller than Rani. Rani is taller than Tina. Who is shortest?",
        options: ["Mina", "Rani", "Tina", "Cannot tell"],
        answer: "Tina",
        hint: "Compare the height statements.",
        explanation: "Tina is shorter than both Mina and Rani.",
      },
    ],
    Hard: [
      {
        question: "All roses are flowers. Some flowers are red. Are all roses red?",
        options: ["Yes", "No", "Always", "Cannot be determined"],
        answer: "Cannot be determined",
        hint: "The statement does not tell us the colour of every rose.",
        explanation: "We know some flowers are red, but not that all roses are red.",
      },
      {
        question: "A clock shows 3:00. What is the angle between its hands?",
        options: ["45°", "60°", "90°", "180°"],
        answer: "90°",
        hint: "The hands make a right angle.",
        explanation: "At 3:00, the hands form a 90-degree angle.",
      },
      {
        question: "If 5 machines make 5 toys in 5 minutes, how long for 10 machines to make 10 toys?",
        options: ["2.5 minutes", "5 minutes", "10 minutes", "15 minutes"],
        answer: "5 minutes",
        hint: "Each machine makes one toy in five minutes.",
        explanation: "Ten machines can make ten toys at the same time in five minutes.",
      },
    ],
  },

  picture: {
    Easy: [
      {
        question: "Which picture shows something we use when it rains?",
        options: ["☂️ Umbrella", "🕶️ Sunglasses", "⚽ Ball", "🍎 Apple"],
        answer: "☂️ Umbrella",
        hint: "It keeps rain away.",
        explanation: "An umbrella helps protect us from rain.",
      },
      {
        question: "Which one can fly?",
        options: ["🐘 Elephant", "🐦 Bird", "🐢 Turtle", "🐄 Cow"],
        answer: "🐦 Bird",
        hint: "Look for the animal with wings.",
        explanation: "Birds have wings and most can fly.",
      },
      {
        question: "Which object tells the time?",
        options: ["📚 Book", "⌚ Watch", "🥄 Spoon", "🧸 Teddy"],
        answer: "⌚ Watch",
        hint: "You can wear it on your wrist.",
        explanation: "A watch tells us the time.",
      },
    ],
    Medium: [
      {
        question: "Which object is used to measure temperature?",
        options: ["🌡️ Thermometer", "📏 Ruler", "⚖️ Scale", "🧭 Compass"],
        answer: "🌡️ Thermometer",
        hint: "It can tell you if you have a fever.",
        explanation: "A thermometer measures temperature.",
      },
      {
        question: "Which one is a source of light?",
        options: ["🪨 Rock", "💡 Bulb", "🪑 Chair", "📦 Box"],
        answer: "💡 Bulb",
        hint: "It brightens a dark room.",
        explanation: "A bulb produces light.",
      },
      {
        question: "Which object helps us find directions?",
        options: ["🧭 Compass", "✏️ Pencil", "🥣 Bowl", "🧤 Glove"],
        answer: "🧭 Compass",
        hint: "It points north.",
        explanation: "A compass helps us find directions.",
      },
    ],
    Hard: [
      {
        question: "Which image represents evaporation?",
        options: ["💧 Water becoming vapour", "❄️ Ice forming", "🌧️ Rain falling", "🪨 A rock"],
        answer: "💧 Water becoming vapour",
        hint: "Think about water heated by the Sun.",
        explanation: "Evaporation changes liquid water into water vapour.",
      },
      {
        question: "Which tool is best for viewing distant stars?",
        options: ["🔬 Microscope", "🔭 Telescope", "📏 Ruler", "⚖️ Scale"],
        answer: "🔭 Telescope",
        hint: "It helps us see objects in space.",
        explanation: "A telescope is used to observe distant objects in space.",
      },
      {
        question: "Which symbol represents a recycling process?",
        options: ["♻️", "❤️", "⭐", "☀️"],
        answer: "♻️",
        hint: "It has three arrows forming a loop.",
        explanation: "The recycling symbol uses three chasing arrows.",
      },
    ],
  },
};

const MEMORY_SYMBOLS = [
  "🐼",
  "🦋",
  "🚀",
  "🍉",
  "🌈",
  "🦁",
  "🐸",
  "🍓",
];

const EMPTY_PROGRESS: ChildProgress = {
  childName: "Little Champion",
  totalGames: 0,
  totalStars: 0,
  currentStreak: 0,
  lastPlayedDate: "",
  games: {},
  completedDates: [],
};

function getTodayKey() {
  const now = new Date();
  const year = now.getFullYear();
  const month = String(now.getMonth() + 1).padStart(2, "0");
  const day = String(now.getDate()).padStart(2, "0");
  return `${year}-${month}-${day}`;
}

function getYesterdayKey() {
  const date = new Date();
  date.setDate(date.getDate() - 1);

  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, "0");
  const day = String(date.getDate()).padStart(2, "0");

  return `${year}-${month}-${day}`;
}

function shuffleArray<T>(items: T[]): T[] {
  const shuffled = [...items];

  for (let i = shuffled.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1));
    [shuffled[i], shuffled[j]] = [shuffled[j], shuffled[i]];
  }

  return shuffled;
}

function createMemoryDeck() {
  return shuffleArray(
    MEMORY_SYMBOLS.flatMap((symbol, index) => [
      { id: `${index}-a`, pairId: index, symbol },
      { id: `${index}-b`, pairId: index, symbol },
    ])
  );
}

function getDefaultGameProgress(): GameProgress {
  return {
    attempts: 0,
    correct: 0,
    totalAnswered: 0,
    stars: 0,
    bestScore: 0,
    recentResults: [],
    difficulty: "Easy",
  };
}

function getDifficultyLabel(difficulty: Difficulty) {
  if (difficulty === "Easy") return "🌱 Starter";
  if (difficulty === "Medium") return "⭐ Growing";
  return "🚀 Expert";
}

function getNextAdaptiveDifficulty(
  currentDifficulty: Difficulty,
  recentResults: boolean[]
): Difficulty {
  if (recentResults.length < 3) {
    return currentDifficulty;
  }

  const recent = recentResults.slice(-3);
  const correctCount = recent.filter(Boolean).length;
  const currentIndex = DIFFICULTY_ORDER.indexOf(currentDifficulty);

  if (correctCount >= 3 && currentIndex < 2) {
    return DIFFICULTY_ORDER[currentIndex + 1];
  }

  if (correctCount <= 1 && currentIndex > 0) {
    return DIFFICULTY_ORDER[currentIndex - 1];
  }

  return currentDifficulty;
}

function getStars(score: number, total: number) {
  if (total === 0) return 0;

  const percentage = score / total;

  if (percentage >= 0.9) return 3;
  if (percentage >= 0.65) return 2;
  if (percentage >= 0.35) return 1;

  return 0;
}

function getGameProgress(
  progress: ChildProgress,
  gameId: GameId
): GameProgress {
  return progress.games[gameId] ?? getDefaultGameProgress();
}

function getGameQuestionCount(gameId: GameId, difficulty: Difficulty) {
  if (gameId === "memory") return MEMORY_SYMBOLS.length;

  return QUESTION_BANK[gameId][difficulty].length;
}

const BrainChallenges: React.FC<BrainChallengesProps> = ({
  childId,
  childName,
}) => {
  const [progress, setProgress] = useState<ChildProgress>(EMPTY_PROGRESS);
  const [isLoaded, setIsLoaded] = useState(false);

  const [activeGame, setActiveGame] = useState<GameId | null>(null);
  const [questionIndex, setQuestionIndex] = useState(0);
  const [selectedAnswer, setSelectedAnswer] = useState<string | null>(null);
  const [showFeedback, setShowFeedback] = useState(false);
  const [showHint, setShowHint] = useState(false);
  const [score, setScore] = useState(0);
  const [gameFinished, setGameFinished] = useState(false);

  const [memoryDeck, setMemoryDeck] = useState<
    { id: string; pairId: number; symbol: string }[]
  >([]);
  const [flippedCards, setFlippedCards] = useState<string[]>([]);
  const [matchedPairs, setMatchedPairs] = useState<number[]>([]);
  const [memoryLocked, setMemoryLocked] = useState(false);

  const [dailyMissionClaimed, setDailyMissionClaimed] = useState(false);

  const storageKey = `brain-challenges-child-${childId || "local-profile"}`;

  // Load this child's own progress.
  useEffect(() => {
    if (!childId) {
      setProgress(EMPTY_PROGRESS);
      setIsLoaded(true);
      return;
    }

    try {
      const saved = localStorage.getItem(storageKey);

      if (saved) {
        const parsed = JSON.parse(saved) as ChildProgress;

        setProgress({
          ...EMPTY_PROGRESS,
          ...parsed,
          games: parsed.games ?? {},
          completedDates: parsed.completedDates ?? [],
        });
      } else {
        setProgress({
          ...EMPTY_PROGRESS,
          childName: childName || "Little Champion",
        });
      }
    } catch {
      setProgress({
        ...EMPTY_PROGRESS,
        childName: childName || "Little Champion",
      });
    }

    setIsLoaded(true);
  }, [childId, childName, storageKey]);

  // Save progress separately for each child ID.
  useEffect(() => {
    if (!isLoaded || !childId) return;

    try {
      localStorage.setItem(storageKey, JSON.stringify(progress));
    } catch (error) {
      console.error("Unable to save Brain Challenges progress:", error);
    }
  }, [progress, storageKey, isLoaded, childId]);

  useEffect(() => {
    if (childName && childName !== progress.childName) {
      setProgress((previous) => ({
        ...previous,
        childName,
      }));
    }
  }, [childName]);

  const today = getTodayKey();

  const todayCompleted = progress.completedDates.includes(today);

  const recommendedGame = useMemo(() => {
    const gamesWithProgress = GAMES.map((game) => {
      const gameProgress = getGameProgress(progress, game.id);

      return {
        game,
        attempts: gameProgress.attempts,
        difficulty: gameProgress.difficulty,
        accuracy:
          gameProgress.totalAnswered > 0
            ? gameProgress.correct / gameProgress.totalAnswered
            : 0,
      };
    });

    const unplayed = gamesWithProgress.find((item) => item.attempts === 0);

    if (unplayed) return unplayed.game;

    return [...gamesWithProgress].sort((a, b) => {
      if (a.accuracy !== b.accuracy) {
        return a.accuracy - b.accuracy;
      }

      return a.attempts - b.attempts;
    })[0].game;
  }, [progress]);

  const completedGameCount = GAMES.filter(
    (game) => getGameProgress(progress, game.id).attempts > 0
  ).length;

  const averageAccuracy = useMemo(() => {
    const games = Object.values(progress.games);

    const totalQuestions = games.reduce(
      (sum, item) => sum + (item?.totalAnswered ?? 0),
      0
    );

    const correctQuestions = games.reduce(
      (sum, item) => sum + (item?.correct ?? 0),
      0
    );

    if (!totalQuestions) return 0;

    return Math.round((correctQuestions / totalQuestions) * 100);
  }, [progress]);

  const skillGroups = useMemo(() => {
    const categories = [
      {
        name: "Memory",
        ids: ["memory"] as GameId[],
        icon: "🧠",
      },
      {
        name: "Number Skills",
        ids: ["number", "maths"] as GameId[],
        icon: "🔢",
      },
      {
        name: "Word Skills",
        ids: ["scramble"] as GameId[],
        icon: "🔤",
      },
      {
        name: "Thinking Skills",
        ids: ["odd-one-out", "pattern", "logic", "picture"] as GameId[],
        icon: "💡",
      },
    ];

    return categories.map((category) => {
      const attempts = category.ids.reduce(
        (sum, id) => sum + getGameProgress(progress, id).attempts,
        0
      );

      const stars = category.ids.reduce(
        (sum, id) => sum + getGameProgress(progress, id).stars,
        0
      );

      return {
        ...category,
        attempts,
        stars,
        percentage: Math.min(100, attempts * 20),
      };
    });
  }, [progress]);

  const currentGame = GAMES.find((game) => game.id === activeGame);

  const currentGameProgress = activeGame
    ? getGameProgress(progress, activeGame)
    : null;

  const currentDifficulty = currentGameProgress?.difficulty ?? "Easy";

  const currentQuestions =
    activeGame && activeGame !== "memory"
      ? QUESTION_BANK[activeGame][currentDifficulty]
      : [];

  const currentQuestion = currentQuestions[questionIndex];

  const startGame = (gameId: GameId) => {
    setActiveGame(gameId);
    setQuestionIndex(0);
    setSelectedAnswer(null);
    setShowFeedback(false);
    setShowHint(false);
    setScore(0);
    setGameFinished(false);
    setFlippedCards([]);
    setMatchedPairs([]);
    setMemoryLocked(false);

    if (gameId === "memory") {
      setMemoryDeck(createMemoryDeck());
    }
  };

  const closeGame = () => {
    setActiveGame(null);
    setGameFinished(false);
    setSelectedAnswer(null);
    setShowFeedback(false);
    setShowHint(false);
    setFlippedCards([]);
    setMatchedPairs([]);
  };

  const finishGame = (finalScore: number, totalQuestions: number) => {
    if (!activeGame) return;

    const earnedStars = getStars(finalScore, totalQuestions);
    const todayKey = getTodayKey();
    const previousGameProgress = getGameProgress(progress, activeGame);

    const accuracyResult =
      totalQuestions > 0 ? finalScore / totalQuestions : 0;

    const resultHistory = [
      ...previousGameProgress.recentResults,
      accuracyResult >= 0.65,
    ].slice(-3);

    const nextDifficulty = getNextAdaptiveDifficulty(
      previousGameProgress.difficulty,
      resultHistory
    );

    const updatedGameProgress: GameProgress = {
      attempts: previousGameProgress.attempts + 1,
      correct: previousGameProgress.correct + finalScore,
      totalAnswered: previousGameProgress.totalAnswered + totalQuestions,
      stars: previousGameProgress.stars + earnedStars,
      bestScore: Math.max(previousGameProgress.bestScore, finalScore),
      recentResults: resultHistory,
      difficulty: nextDifficulty,
    };

    setProgress((previous) => {
      const wasPlayedYesterday =
        previous.lastPlayedDate === getYesterdayKey();

      const isFirstGameToday = !previous.completedDates.includes(todayKey);

      const completedDates = isFirstGameToday
        ? [...previous.completedDates, todayKey].slice(-60)
        : previous.completedDates;

      return {
        ...previous,
        totalGames: previous.totalGames + 1,
        totalStars: previous.totalStars + earnedStars,
        currentStreak: isFirstGameToday
          ? previous.lastPlayedDate === todayKey
            ? previous.currentStreak
            : wasPlayedYesterday
              ? previous.currentStreak + 1
              : 1
          : previous.currentStreak,
        lastPlayedDate: todayKey,
        completedDates,
        games: {
          ...previous.games,
          [activeGame]: updatedGameProgress,
        },
      };
    });

    setGameFinished(true);
    setShowFeedback(false);
    setSelectedAnswer(null);
    setDailyMissionClaimed(true);
  };

  const handleAnswer = (answer: string) => {
    if (!currentQuestion || showFeedback) return;

    setSelectedAnswer(answer);
    setShowFeedback(true);

    if (answer === currentQuestion.answer) {
      setScore((previous) => previous + 1);
    }
  };

  const nextQuestion = () => {
    if (!activeGame || activeGame === "memory") return;

    if (questionIndex + 1 >= currentQuestions.length) {
      const finalScore =
        score +
        (selectedAnswer === currentQuestion?.answer ? 0 : 0);

      finishGame(finalScore, currentQuestions.length);
      return;
    }

    setQuestionIndex((previous) => previous + 1);
    setSelectedAnswer(null);
    setShowFeedback(false);
    setShowHint(false);
  };

  const handleMemoryCard = (cardId: string, pairId: number) => {
    if (
      memoryLocked ||
      flippedCards.includes(cardId) ||
      matchedPairs.includes(pairId) ||
      gameFinished
    ) {
      return;
    }

    const nextFlipped = [...flippedCards, cardId];
    setFlippedCards(nextFlipped);

    if (nextFlipped.length === 2) {
      setMemoryLocked(true);

      const firstCard = memoryDeck.find(
        (card) => card.id === nextFlipped[0]
      );

      const secondCard = memoryDeck.find(
        (card) => card.id === nextFlipped[1]
      );

      if (firstCard && secondCard && firstCard.pairId === secondCard.pairId) {
        const nextMatched = [...matchedPairs, pairId];
        setMatchedPairs(nextMatched);
        setScore((previous) => previous + 1);

        if (nextMatched.length === MEMORY_SYMBOLS.length) {
          window.setTimeout(() => {
            finishGame(MEMORY_SYMBOLS.length, MEMORY_SYMBOLS.length);
          }, 500);
        }

        window.setTimeout(() => {
          setFlippedCards([]);
          setMemoryLocked(false);
        }, 650);
      } else {
        window.setTimeout(() => {
          setFlippedCards([]);
          setMemoryLocked(false);
        }, 900);
      }
    }
  };

  const getFeedbackClass = () => {
    if (!showFeedback || !currentQuestion) return "";

    return selectedAnswer === currentQuestion.answer
      ? "bc-feedback-correct"
      : "bc-feedback-wrong";
  };

  if (!isLoaded) {
    return (
      <div className="bc-page">
        <div className="bc-loading">
          <span>🧠</span>
          <p>Getting your brain games ready...</p>
        </div>
      </div>
    );
  }

  return (
    <main className="bc-page">
      {/* HERO */}
      <section className="bc-hero">
        <div className="bc-hero-content">
          <div className="bc-hero-badge">
            ✨ YOUR PERSONAL BRAIN PLAYGROUND
          </div>

          <h1 className="bc-hero-title">
            Hello, {progress.childName}! 👋
            <br />
            Ready to train your brain?
          </h1>

          <p className="bc-hero-text">
            Every little challenge helps your brain grow stronger.
            Play, explore, learn and celebrate your progress!
          </p>

          <div className="bc-hero-actions">
            <button
              className="bc-primary-btn"
              onClick={() => startGame(recommendedGame.id)}
            >
              🚀 Start My Challenge
            </button>

            <span className="bc-hero-note">
              🎯 Your challenges adjust as you improve
            </span>
          </div>
        </div>

        <div className="bc-hero-illustration" aria-hidden="true">
          <div className="bc-hero-orbit bc-orbit-one">⭐</div>
          <div className="bc-hero-orbit bc-orbit-two">💡</div>
          <div className="bc-hero-orbit bc-orbit-three">🧩</div>
          <div className="bc-hero-brain">🧠</div>
          <div className="bc-hero-sparkle">✨</div>
        </div>
      </section>

      {/* PERSONAL STATS */}
      <section className="bc-stats">
        <div className="bc-stat-card">
          <span className="bc-stat-icon">🏆</span>
          <div>
            <strong>{progress.totalStars}</strong>
            <span>Stars earned</span>
          </div>
        </div>

        <div className="bc-stat-card">
          <span className="bc-stat-icon">🎮</span>
          <div>
            <strong>{progress.totalGames}</strong>
            <span>Games completed</span>
          </div>
        </div>

        <div className="bc-stat-card">
          <span className="bc-stat-icon">🔥</span>
          <div>
            <strong>{progress.currentStreak}</strong>
            <span>Day streak</span>
          </div>
        </div>

        <div className="bc-stat-card">
          <span className="bc-stat-icon">🎯</span>
          <div>
            <strong>{averageAccuracy}%</strong>
            <span>Answer accuracy</span>
          </div>
        </div>
      </section>

      {/* DAILY MISSION */}
      <section className="bc-daily-mission">
        <div className="bc-daily-icon">🌟</div>

        <div className="bc-daily-content">
          <span className="bc-section-eyebrow">TODAY'S LITTLE MISSION</span>
          <h2>Complete one brain challenge today!</h2>
          <p>
            A little practice every day helps your thinking skills grow.
          </p>
        </div>

        <div className="bc-daily-status">
          {todayCompleted ? (
            <span className="bc-mission-complete">
              <span>✓</span> Mission complete
            </span>
          ) : (
            <button
              className="bc-secondary-btn"
              onClick={() => startGame(recommendedGame.id)}
            >
              Play now →
            </button>
          )}
        </div>
      </section>

      {/* RECOMMENDED GAME */}
      <section className="bc-section">
        <div className="bc-section-heading">
          <div>
            <span className="bc-section-eyebrow">PICKED FOR YOU</span>
            <h2>Your next brain adventure</h2>
            <p>A challenge selected from your personal learning progress.</p>
          </div>
        </div>

        <div className="bc-recommended-card">
          <div className={`bc-recommended-icon bc-${recommendedGame.color}`}>
            {recommendedGame.icon}
          </div>

          <div className="bc-recommended-content">
            <span className="bc-recommended-label">
              ✨ RECOMMENDED CHALLENGE
            </span>
            <h3>{recommendedGame.title}</h3>
            <p>{recommendedGame.description}</p>
            <div className="bc-recommended-meta">
              <span>⏱ {recommendedGame.estimatedMinutes} min</span>
              <span>
                {getDifficultyLabel(
                  getGameProgress(progress, recommendedGame.id).difficulty
                )}
              </span>
            </div>
          </div>

          <button
            className="bc-primary-btn"
            onClick={() => startGame(recommendedGame.id)}
          >
            Play challenge →
          </button>
        </div>
      </section>

      {/* SKILL PROGRESS */}
      <section className="bc-section">
        <div className="bc-section-heading">
          <div>
            <span className="bc-section-eyebrow">MY LEARNING JOURNEY</span>
            <h2>My brain skills</h2>
            <p>Watch your skills grow as you complete more challenges.</p>
          </div>
        </div>

        <div className="bc-skill-grid">
          {skillGroups.map((skill) => (
            <div className="bc-skill-card" key={skill.name}>
              <div className="bc-skill-top">
                <span className="bc-skill-icon">{skill.icon}</span>
                <div>
                  <h3>{skill.name}</h3>
                  <p>{skill.attempts} challenges completed</p>
                </div>
              </div>

              <div className="bc-skill-progress">
                <div
                  className="bc-skill-progress-fill"
                  style={{ width: `${skill.percentage}%` }}
                />
              </div>

              <div className="bc-skill-bottom">
                <span>{skill.percentage}% journey</span>
                <span>⭐ {skill.stars}</span>
              </div>
            </div>
          ))}
        </div>
      </section>

      {/* GAME LIBRARY */}
      <section className="bc-section">
        <div className="bc-section-heading bc-games-heading">
          <div>
            <span className="bc-section-eyebrow">EXPLORE AND PLAY</span>
            <h2>Choose your brain challenge</h2>
            <p>Different games help you practise different thinking skills.</p>
          </div>

          <span className="bc-game-count">
            {completedGameCount} / {GAMES.length} explored
          </span>
        </div>

        <div className="bc-game-grid">
          {GAMES.map((game) => {
            const gameProgress = getGameProgress(progress, game.id);
            const isPlayed = gameProgress.attempts > 0;

            return (
              <article
                className={`bc-game-card bc-game-${game.color}`}
                key={game.id}
              >
                <div className="bc-game-card-top">
                  <div className="bc-game-icon">{game.icon}</div>

                  {isPlayed ? (
                    <span className="bc-played-badge">✓ Played</span>
                  ) : (
                    <span className="bc-new-badge">NEW</span>
                  )}
                </div>

                <div className="bc-game-card-content">
                  <span className="bc-game-category">{game.category}</span>
                  <h3>{game.title}</h3>
                  <p>{game.description}</p>
                </div>

                <div className="bc-game-card-meta">
                  <span>⏱ {game.estimatedMinutes} min</span>
                  <span>
                    {getDifficultyLabel(gameProgress.difficulty)}
                  </span>
                </div>

                <div className="bc-game-card-footer">
                  <div className="bc-game-stars">
                    {"⭐".repeat(Math.min(gameProgress.stars, 5))}
                    {gameProgress.stars === 0 && (
                      <span>Not started yet</span>
                    )}
                  </div>

                  <button
                    className="bc-play-btn"
                    onClick={() => startGame(game.id)}
                  >
                    {isPlayed ? "Play again" : "Play now"} →
                  </button>
                </div>
              </article>
            );
          })}
        </div>
      </section>

      {/* ACHIEVEMENTS */}
      <section className="bc-section">
        <div className="bc-section-heading">
          <div>
            <span className="bc-section-eyebrow">LITTLE WINS MATTER</span>
            <h2>My achievements</h2>
            <p>Every challenge is a chance to earn a new achievement.</p>
          </div>
        </div>

        <div className="bc-achievement-grid">
          <div
            className={`bc-achievement-card ${
              progress.totalGames >= 1 ? "bc-achievement-unlocked" : ""
            }`}
          >
            <span>🌱</span>
            <h3>First Step</h3>
            <p>Complete your first challenge.</p>
            <small>{progress.totalGames >= 1 ? "Unlocked ✓" : "Locked"}</small>
          </div>

          <div
            className={`bc-achievement-card ${
              progress.totalGames >= 5 ? "bc-achievement-unlocked" : ""
            }`}
          >
            <span>🚀</span>
            <h3>Brain Explorer</h3>
            <p>Complete 5 challenges.</p>
            <small>{progress.totalGames >= 5 ? "Unlocked ✓" : "Locked"}</small>
          </div>

          <div
            className={`bc-achievement-card ${
              progress.totalStars >= 10 ? "bc-achievement-unlocked" : ""
            }`}
          >
            <span>⭐</span>
            <h3>Star Collector</h3>
            <p>Collect 10 stars.</p>
            <small>{progress.totalStars >= 10 ? "Unlocked ✓" : "Locked"}</small>
          </div>

          <div
            className={`bc-achievement-card ${
              progress.currentStreak >= 3 ? "bc-achievement-unlocked" : ""
            }`}
          >
            <span>🔥</span>
            <h3>Super Streak</h3>
            <p>Play on 3 days in a row.</p>
            <small>
              {progress.currentStreak >= 3 ? "Unlocked ✓" : "Locked"}
            </small>
          </div>
        </div>
      </section>

      {/* GAME MODAL */}
      {activeGame && currentGame && (
        <div
          className="bc-modal-overlay"
          role="presentation"
          onMouseDown={(event) => {
            if (event.target === event.currentTarget) closeGame();
          }}
        >
          <section
            className="bc-modal"
            role="dialog"
            aria-modal="true"
            aria-label={`${currentGame.title} game`}
          >
            <div className="bc-modal-header">
              <div className="bc-modal-title">
                <span>{currentGame.icon}</span>
                <div>
                  <h2>{currentGame.title}</h2>
                  <p>
                    {activeGame === "memory"
                      ? "Find all matching pairs."
                      : `${currentDifficulty} level · Adaptive challenge`}
                  </p>
                </div>
              </div>

              <button
                className="bc-modal-close"
                onClick={closeGame}
                aria-label="Close game"
              >
                ×
              </button>
            </div>

            {!gameFinished && (
              <div className="bc-modal-progress">
                <div className="bc-progress-label">
                  <span>
                    {activeGame === "memory"
                      ? `${matchedPairs.length} of ${MEMORY_SYMBOLS.length} pairs`
                      : `Question ${questionIndex + 1} of ${currentQuestions.length}`}
                  </span>

                  <span>⭐ {score}</span>
                </div>

                <div className="bc-progress-track">
                  <div
                    className="bc-progress-fill"
                    style={{
                      width:
                        activeGame === "memory"
                          ? `${(matchedPairs.length / MEMORY_SYMBOLS.length) * 100}%`
                          : `${((questionIndex + 1) / currentQuestions.length) * 100}%`,
                    }}
                  />
                </div>
              </div>
            )}

            {gameFinished ? (
              <div className="bc-result">
                <div className="bc-result-emoji">
                  {getStars(score, activeGame === "memory" ? MEMORY_SYMBOLS.length : currentQuestions.length) >= 2
                    ? "🏆"
                    : "🌟"}
                </div>

                <h2>Wonderful work, {progress.childName}!</h2>

                <p>You completed the {currentGame.title} challenge.</p>

                <div className="bc-result-score">
                  <strong>
                    {score}/
                    {activeGame === "memory"
                      ? MEMORY_SYMBOLS.length
                      : currentQuestions.length}
                  </strong>
                  <span>Correct answers</span>
                </div>

                <div className="bc-result-stars">
                  {Array.from(
                    {
                      length: getStars(
                        score,
                        activeGame === "memory"
                          ? MEMORY_SYMBOLS.length
                          : currentQuestions.length
                      ),
                    },
                    (_, index) => (
                      <span key={index}>⭐</span>
                    )
                  )}
                </div>

                <div className="bc-adaptive-message">
                  <span>🧠</span>
                  <p>
                    Your next challenge will adjust based on how you did.
                    Keep practising!
                  </p>
                </div>

                <div className="bc-result-actions">
                  <button
                    className="bc-secondary-btn"
                    onClick={closeGame}
                  >
                    Back to challenges
                  </button>

                  <button
                    className="bc-primary-btn"
                    onClick={() => startGame(activeGame)}
                  >
                    Play again ↻
                  </button>
                </div>
              </div>
            ) : activeGame === "memory" ? (
              <div className="bc-memory-game">
                <div className="bc-game-instruction">
                  Find the matching pairs. Remember where each picture is!
                </div>

                <div className="bc-memory-grid">
                  {memoryDeck.map((card) => {
                    const isFlipped = flippedCards.includes(card.id);
                    const isMatched = matchedPairs.includes(card.pairId);

                    return (
                      <button
                        className={`bc-memory-card ${
                          isFlipped || isMatched ? "bc-memory-flipped" : ""
                        } ${isMatched ? "bc-memory-matched" : ""}`}
                        key={card.id}
                        onClick={() =>
                          handleMemoryCard(card.id, card.pairId)
                        }
                        disabled={isMatched || memoryLocked}
                        aria-label={
                          isFlipped || isMatched
                            ? card.symbol
                            : "Hidden memory card"
                        }
                      >
                        {isFlipped || isMatched ? card.symbol : "?"}
                      </button>
                    );
                  })}
                </div>

                <div className="bc-memory-footer">
                  <span>Matched pairs: {matchedPairs.length}</span>
                  <span>Keep looking! 💜</span>
                </div>
              </div>
            ) : (
              <div className="bc-quiz-game">
                {currentQuestion && (
                  <>
                    <div className="bc-question">
                      <span className="bc-question-number">
                        CHALLENGE {questionIndex + 1}
                      </span>

                      <h3>{currentQuestion.question}</h3>
                    </div>

                    <div className="bc-options">
                      {currentQuestion.options.map((option, index) => {
                        const isSelected = selectedAnswer === option;
                        const isCorrect = option === currentQuestion.answer;

                        let optionClass = "";

                        if (showFeedback && isCorrect) {
                          optionClass = "bc-option-correct";
                        } else if (
                          showFeedback &&
                          isSelected &&
                          !isCorrect
                        ) {
                          optionClass = "bc-option-wrong";
                        }

                        return (
                          <button
                            key={`${option}-${index}`}
                            className={`bc-option ${optionClass}`}
                            onClick={() => handleAnswer(option)}
                            disabled={showFeedback}
                          >
                            <span className="bc-option-letter">
                              {String.fromCharCode(65 + index)}
                            </span>

                            <span>{option}</span>

                            {showFeedback && isCorrect && (
                              <span className="bc-option-result">✓</span>
                            )}

                            {showFeedback && isSelected && !isCorrect && (
                              <span className="bc-option-result">×</span>
                            )}
                          </button>
                        );
                      })}
                    </div>

                    {!showFeedback && (
                      <div className="bc-hint-area">
                        <button
                          className="bc-hint-btn"
                          onClick={() => setShowHint((previous) => !previous)}
                        >
                          💡 {showHint ? "Hide hint" : "Need a hint?"}
                        </button>

                        {showHint && (
                          <div className="bc-hint-box">
                            {currentQuestion.hint}
                          </div>
                        )}
                      </div>
                    )}

                    {showFeedback && (
                      <div className={`bc-feedback ${getFeedbackClass()}`}>
                        <div className="bc-feedback-heading">
                          {selectedAnswer === currentQuestion.answer
                            ? "🎉 Brilliant! That's correct!"
                            : "💜 Good try! Keep learning!"}
                        </div>

                        <p>{currentQuestion.explanation}</p>

                        <button
                          className="bc-primary-btn"
                          onClick={nextQuestion}
                        >
                          {questionIndex + 1 === currentQuestions.length
                            ? "See my result →"
                            : "Next question →"}
                        </button>
                      </div>
                    )}
                  </>
                )}
              </div>
            )}
          </section>
        </div>
      )}
    </main>
  );
};

export default BrainChallenges;
