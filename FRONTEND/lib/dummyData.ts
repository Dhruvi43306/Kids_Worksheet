// ============================================================
// DUMMY DATA — replaces the .NET backend until API is ready
// ============================================================

export type Difficulty = "Easy" | "Medium" | "Hard" | "Mixed";
export type Grade =
  | "Preschool"
  | "Kindergarten"
  | "Grade 1"
  | "Grade 2"
  | "Grade 3"
  | "Grade 4"
  | "Grade 5";

// ─── Categories ─────────────────────────────────────────────
export interface Category {
  id: string;
  name: string;
  slug: string;
  description: string;
  icon: string;
  color: string;
  gradient: string;
  topicCount: number;
  worksheetCount: number;
  topics: Topic[];
}

// ─── Topics ─────────────────────────────────────────────────
export interface Topic {
  id: string;
  name: string;
  slug: string;
  description: string;
  icon: string;
  worksheetCount: number;
  grades: Grade[];
  difficulty: Difficulty[];
  categoryId: string;
  color: string;
}

// ─── Worksheets ─────────────────────────────────────────────
export interface Worksheet {
  id: string;
  title: string;
  description: string;
  categoryId: string;
  categoryName: string;
  topicId: string;
  topicName: string;
  grades: Grade[];
  difficulty: Difficulty;
  questionCount: number;
  downloads: number;
  rating: number;
  icon: string;
  color: string;
  tags: string[];
}

// ─── Questions ───────────────────────────────────────────────
// export type QuestionType =
//   | "Identify"
//   | "CircleOdd"
//   | "CircleEven"
//   | "TrueFalse"
//   | "EmojiCount"
//   | "ShapeCount"
//   | "ObjectCount"
//   | "Pattern"
//   | "Sorting"
//   | "Reasoning"
//   | "FillBlank"
//   | "MultipleChoice"
//   | "MatchPairs";

export interface Question {
  id: number;
  question: string;
  number?: number;
  numbers?: number[];
  emoji?: string;
  count?: number;
  shape?: string;
  options?: string[];
  answer: string | string[];
  hint?: string;
}

// ─── School Details ──────────────────────────────────────────
export interface SchoolDetails {
  schoolName: string;
  studentName: string;
  grade: string;
  section: string;
  rollNumber: string;
  teacherName: string;
  date: string;
  academicYear: string;
  logoUrl?: string;
}

// ─── Categories Data ─────────────────────────────────────────
export const categories: Category[] = [
  {
    id: "math",
    name: "Math",
    slug: "math",
    description: "Build number confidence with engaging arithmetic, shapes, and logic activities.",
    icon: "🔢",
    color: "#4F8EF7",
    gradient: "linear-gradient(135deg, #4F8EF7 0%, #7B5EA7 100%)",
    topicCount: 5,
    worksheetCount: 75,
    topics: [],
  },
  {
    id: "reading",
    name: "Reading",
    slug: "reading",
    description: "Strengthen comprehension with stories, characters, and reading practice.",
    icon: "📚",
    color: "#4F8EF7",
    gradient: "linear-gradient(135deg, #4F8EF7 0%, #7B5EA7 100%)",
    topicCount: 4,
    worksheetCount: 53,
    topics: [],
  },
  {
    id: "writing",
    name: "Writing",
    slug: "writing",
    description: "Develop handwriting, creative writing, and storytelling skills.",
    icon: "✏️",
    color: "#AB47BC",
    gradient: "linear-gradient(135deg, #AB47BC 0%, #EC407A 100%)",
     topicCount: 5,
    worksheetCount: 65,
    topics: [],
  },
  
  // {
  //   id: "general-knowledge",
  //   name: "General Knowledge",
  //   slug: "generalknowledge",
  //   description: "Broaden horizons with fascinating facts about the world around us.",
  //   icon: "🌍",
  //   color: "#26C6DA",
  //   gradient: "linear-gradient(135deg, #26C6DA 0%, #66BB6A 100%)",
  //   topicCount: 0,
  //   worksheetCount: 0,
  //   topics: [],
  // },
  {
    id: "arts",
    name: "Arts & Creativity",
    slug: "/arts-crafts/drawing",
    description: "Unlock imagination with coloring, drawing, crafts, and creative activities.",
    icon: "🎨",
    color: "#EC407A",
    gradient: "linear-gradient(135deg, #EC407A 0%, #AB47BC 100%)",
     topicCount: 0,
    worksheetCount: 0,
    topics: [],
  },
];

// ─── Popular Worksheets ──────────────────────────────────────
// export const popularWorksheets: Worksheet[] = [
//   { id: "ws-1", title: "Odd & Even Adventure", description: "Identify odd and even numbers through fun visual activities", categoryId: "math", categoryName: "Math", topicId: "math-odd-even", topicName: "Odd & Even", grades: ["Grade 1", "Grade 2", "Grade 3"], difficulty: "Easy", questionCount: 15, downloads: 4823, rating: 4.9, icon: "🔀", color: "#7B5EA7", tags: ["numbers", "counting", "visual"] },
//   { id: "ws-2", title: "Addition Adventure", description: "Single and double digit addition with pictures and number lines", categoryId: "math", categoryName: "Math", topicId: "math-addition", topicName: "Addition", grades: ["Grade 1", "Grade 2"], difficulty: "Easy", questionCount: 20, downloads: 3971, rating: 4.8, icon: "➕", color: "#43B89C", tags: ["addition", "arithmetic", "numbers"] },
//   { id: "ws-3", title: "Animal Matching Fun", description: "Match animals to their homes, sounds, and food", categoryId: "puzzles", categoryName: "Puzzles", topicId: "puz-matching", topicName: "Matching", grades: ["Kindergarten", "Grade 1", "Grade 2"], difficulty: "Easy", questionCount: 10, downloads: 3654, rating: 4.8, icon: "🦁", color: "#F7C948", tags: ["animals", "matching", "visual"] },
//   { id: "ws-4", title: "Phonics Practice", description: "Letter sounds, blends, and beginning word recognition", categoryId: "english", categoryName: "English", topicId: "eng-phonics", topicName: "Phonics", grades: ["Kindergarten", "Grade 1"], difficulty: "Easy", questionCount: 12, downloads: 3289, rating: 4.7, icon: "🔊", color: "#43B89C", tags: ["phonics", "reading", "letters"] },
//   { id: "ws-5", title: "Space Explorer", description: "Learn about planets, stars, and the solar system", categoryId: "science", categoryName: "Science", topicId: "sci-space", topicName: "Space", grades: ["Grade 2", "Grade 3", "Grade 4"], difficulty: "Medium", questionCount: 15, downloads: 2988, rating: 4.9, icon: "🚀", color: "#5C6BC0", tags: ["space", "planets", "science"] },
//   { id: "ws-6", title: "Multiplication Magic", description: "Times tables 1–10 with visual aids and practice grids", categoryId: "math", categoryName: "Math", topicId: "math-multiplication", topicName: "Multiplication", grades: ["Grade 2", "Grade 3", "Grade 4"], difficulty: "Medium", questionCount: 25, downloads: 2756, rating: 4.7, icon: "✖️", color: "#F7C948", tags: ["multiplication", "times tables", "arithmetic"] },
//   { id: "ws-7", title: "Story Reading Fun", description: "Short story with comprehension questions and vocabulary", categoryId: "reading", categoryName: "Reading", topicId: "read-stories", topicName: "Short Stories", grades: ["Grade 1", "Grade 2", "Grade 3"], difficulty: "Easy", questionCount: 8, downloads: 2543, rating: 4.8, icon: "📚", color: "#F4845F", tags: ["reading", "comprehension", "stories"] },
//   { id: "ws-8", title: "Creative Coloring World", description: "Imaginative coloring scenes with hidden objects", categoryId: "arts", categoryName: "Arts", topicId: "art-coloring", topicName: "Coloring", grades: ["Preschool", "Kindergarten", "Grade 1"], difficulty: "Easy", questionCount: 5, downloads: 5102, rating: 4.9, icon: "🎨", color: "#EC407A", tags: ["coloring", "art", "creative"] },
// ];

// ─── Grades ──────────────────────────────────────────────────
// export const grades = [
//   { id: "preschool", name: "Preschool", ageRange: "3–4 years", icon: "🌟", color: "#EC407A" },
//   { id: "kindergarten", name: "Kindergarten", ageRange: "4–5 years", icon: "🦋", color: "#AB47BC" },
//   { id: "grade-1", name: "Grade 1", ageRange: "5–6 years", icon: "🌈", color: "#42A5F5" },
//   { id: "grade-2", name: "Grade 2", ageRange: "6–7 years", icon: "🚀", color: "#43B89C" },
//   { id: "grade-3", name: "Grade 3", ageRange: "7–8 years", icon: "⭐", color: "#F7C948" },
//   { id: "grade-4", name: "Grade 4", ageRange: "8–9 years", icon: "🧩", color: "#F4845F" },
//   { id: "grade-5", name: "Grade 5", ageRange: "9–10 years", icon: "🏆", color: "#66BB6A" },
// ];

// ─── ODD & EVEN DUMMY QUESTIONS ──────────────────────────────
// export function generateOddEvenQuestions(
//   count: number = 10,
//   questionTypes: string[] = ["Mixed"],
//   visualStyle: string = "Mixed"
// ): Question[] {
//   const emojis = ["🍎", "🌟", "🐶", "🦋", "🎈", "🌸", "🍕", "⚽", "🎨", "🚀", "🐱", "🍦", "🎵", "🌍", "🏆"];
//   const shapes = ["circle", "star", "heart", "triangle", "square", "diamond"];
//   const objects = ["pencil", "book", "apple", "balloon", "flower"];

//   const allTypes: QuestionType[] = ["Identify", "TrueFalse", "EmojiCount", "ShapeCount", "Pattern", "Sorting", "Reasoning", "CircleOdd", "CircleEven"];
//   const resolvedTypes = questionTypes.includes("Mixed") ? allTypes : questionTypes as QuestionType[];

//   const questions: Question[] = [];

//   for (let i = 0; i < count; i++) {
//     const type = resolvedTypes[i % resolvedTypes.length];
//     const num = Math.floor(Math.random() * 20) + 1;
//     const isOdd = num % 2 !== 0;

//     switch (type) {
//       case "Identify":
//         questions.push({
//           id: i + 1,
//           type: "Identify",
//           question: `Is ${num} odd or even?`,
//           number: num,
//           options: ["Odd", "Even"],
//           answer: isOdd ? "Odd" : "Even",
//           hint: "Think: can you share it equally into two groups?"
//         });
//         break;
//       case "TrueFalse":
//         questions.push({
//           id: i + 1,
//           type: "TrueFalse",
//           question: `${num} is an ${isOdd ? "odd" : "even"} number. True or False?`,
//           number: num,
//           options: ["True", "False"],
//           answer: "True",
//         });
//         break;
//       case "EmojiCount": {
//         const emoji = emojis[i % emojis.length];
//         const cnt = Math.floor(Math.random() * 9) + 2;
//         questions.push({
//           id: i + 1,
//           type: "EmojiCount",
//           question: `Count the ${emoji}. Is the number odd or even?`,
//           emoji,
//           count: cnt,
//           options: ["Odd", "Even"],
//           answer: cnt % 2 !== 0 ? "Odd" : "Even",
//         });
//         break;
//       }
//       case "ShapeCount": {
//         const shape = shapes[i % shapes.length];
//         const cnt = Math.floor(Math.random() * 9) + 2;
//         questions.push({
//           id: i + 1,
//           type: "ShapeCount",
//           question: `Count the ${shape}s. Is the number odd or even?`,
//           shape,
//           count: cnt,
//           options: ["Odd", "Even"],
//           answer: cnt % 2 !== 0 ? "Odd" : "Even",
//         });
//         break;
//       }
//       case "Pattern": {
//         const start = Math.floor(Math.random() * 5) * 2 + 1;
//         const nums = [start, start + 2, start + 4, start + 6, 0];
//         questions.push({
//           id: i + 1,
//           type: "Pattern",
//           question: `Complete the pattern: ${nums.slice(0, 4).join(", ")}, ___`,
//           numbers: nums.slice(0, 4),
//           options: [`${start + 8}`, `${start + 7}`, `${start + 9}`, `${start + 6}`],
//           answer: `${start + 8}`,
//         });
//         break;
//       }
//       case "CircleOdd":
//       case "CircleEven": {
//         const numSet = Array.from({ length: 6 }, () => Math.floor(Math.random() * 18) + 1);
//         const targetOdd = type === "CircleOdd";
//         questions.push({
//           id: i + 1,
//           type,
//           question: `Circle all the ${targetOdd ? "ODD" : "EVEN"} numbers.`,
//           numbers: numSet,
//           answer: numSet.filter(n => targetOdd ? n % 2 !== 0 : n % 2 === 0).map(String),
//         });
//         break;
//       }
//       case "Sorting":
//         questions.push({
//           id: i + 1,
//           type: "Sorting",
//           question: "Sort these numbers into the correct boxes.",
//           numbers: [3, 8, 15, 4, 11, 6, 7, 12],
//           answer: ["3", "15", "11", "7"],
//           hint: "Odd numbers cannot be divided equally into two groups."
//         });
//         break;
//       case "Reasoning":
//         questions.push({
//           id: i + 1,
//           type: "Reasoning",
//           question: "Emma has 9 stickers. She wants to share them equally with her friend. Can she do it without any leftovers?",
//           options: ["Yes, she can share equally", "No, there will be a leftover"],
//           answer: "No, there will be a leftover",
//           hint: "9 is an odd number — it cannot be split into two equal groups.",
//         });
//         break;
//       default:
//         questions.push({
//           id: i + 1,
//           type: "Identify",
//           question: `Is ${num} odd or even?`,
//           number: num,
//           options: ["Odd", "Even"],
//           answer: isOdd ? "Odd" : "Even",
//         });
//     }
//   }
//   return questions;
// }

// ─── Worksheet Generator Config ───────────────────────────────
// export const worksheetLevels = [
//   { id: "early", label: "Early Learner", icon: "🌟", description: "Ages 4–5, very simple" },
//   { id: "grade1", label: "Grade 1", icon: "🌈", description: "Ages 5–6, basic" },
//   { id: "grade2", label: "Grade 2", icon: "🚀", description: "Ages 6–7, developing" },
//   { id: "grade3", label: "Grade 3", icon: "⭐", description: "Ages 7–8, confident" },
// ];

// export const worksheetDifficulties = [
//   { id: "easy", label: "Easy", icon: "😊", color: "#66BB6A" },
//   { id: "medium", label: "Medium", icon: "🤔", color: "#F7C948" },
//   { id: "hard", label: "Hard", icon: "💪", color: "#F4845F" },
//   { id: "mixed", label: "Mixed", icon: "🎲", color: "#AB47BC" },
// ];

// export const worksheetQuestionCounts = [5, 10, 15, 20, 25];

export const worksheetVisualStyles = [
  { id: "mixed", label: "Mixed", icon: "🎲" },
  { id: "numbers", label: "Numbers", icon: "🔢" },
  { id: "emojis", label: "Emojis", icon: "😊" },
  { id: "shapes", label: "Shapes", icon: "🔷" },
  { id: "objects", label: "Objects", icon: "🎒" },
  { id: "patterns", label: "Patterns", icon: "🔁" },
];

// export const worksheetQuestionTypes = [
//   { id: "Mixed", label: "Mixed", icon: "🎲" },
//   { id: "Identify", label: "Identify", icon: "🔍" },
//   { id: "CircleOdd", label: "Circle Odd", icon: "⭕" },
//   { id: "CircleEven", label: "Circle Even", icon: "⭕" },
//   { id: "TrueFalse", label: "True / False", icon: "✅" },
//   { id: "EmojiCount", label: "Emoji Count", icon: "😊" },
//   { id: "ShapeCount", label: "Shape Count", icon: "🔷" },
//   { id: "Pattern", label: "Patterns", icon: "🔁" },
//   { id: "Sorting", label: "Sorting", icon: "📦" },
//   { id: "Reasoning", label: "Reasoning", icon: "💡" },
// ];

export const defaultSchoolDetails: SchoolDetails = {
  schoolName: "",
  studentName: "",
  grade: "",
  section: "",
  rollNumber: "",
  teacherName: "",
  date: new Date().toLocaleDateString("en-GB"),
  academicYear: "2025–2026",
};

// ─── Helper functions ─────────────────────────────────────────
export function getCategoryById(id: string): Category | undefined {
  return categories.find((c) => c.id === id);
}

export function getCategoryBySlug(slug: string): Category | undefined {
  return categories.find((c) => c.slug === slug);
}
