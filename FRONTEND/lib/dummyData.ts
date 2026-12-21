export type Difficulty = "Easy" | "Medium" | "Hard" | "Mixed";
export type Grade =
  | "Preschool"
  | "Kindergarten"
  | "Grade 1"
  | "Grade 2"
  | "Grade 3";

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
    description:
      "Build number confidence with engaging arithmetic, shapes, and logic activities.",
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
    description:
      "Strengthen comprehension with stories, characters, and reading practice.",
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
    description:
      "Develop handwriting, creative writing, and storytelling skills.",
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
    description:
      "Unlock imagination with coloring, drawing, crafts, and creative activities.",
    icon: "🎨",
    color: "#EC407A",
    gradient: "linear-gradient(135deg, #EC407A 0%, #AB47BC 100%)",
    topicCount: 0,
    worksheetCount: 0,
    topics: [],
  },
];

export const worksheetVisualStyles = [
  { id: "mixed", label: "Mixed", icon: "🎲" },
  { id: "numbers", label: "Numbers", icon: "🔢" },
  { id: "emojis", label: "Emojis", icon: "😊" },
  { id: "shapes", label: "Shapes", icon: "🔷" },
  { id: "objects", label: "Objects", icon: "🎒" },
  { id: "patterns", label: "Patterns", icon: "🔁" },
];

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
