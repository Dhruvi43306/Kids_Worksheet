"use client";

import { AlertCircle } from "lucide-react";
import type { GeneratedQuestion } from "@/app/worksheet/type";
import { parseQuestionData, parseCorrectAnswers } from "./questionHelpers";
import { resolveQuestionComponent } from "./dynamicQuestionLoader";
import "@/styles/worksheet.css";

export interface GeneratedQuestionRendererProps {
  question: GeneratedQuestion;
  showAnswers: boolean;
  userAnswer: any;
  onAnswerChange: (value: any) => void;
}

const functionalWritingTypes = [
  "WRITE_GREETING_CARD",
  "WRITE_SIMPLE_INVITATION",
  "WRITE_SHORT_MESSAGE",
  "WRITE_FEW_LINE_ABOUT_DAILY_ROUTINE",
];

export default function GeneratedQuestionRenderer({
  question,
  showAnswers,
  userAnswer,
  onAnswerChange,
}: GeneratedQuestionRendererProps) {
  console.log("RAW QUESTION DATA JSON:", question.questionDataJson);
  console.log("RAW CORRECT ANSWER:", question.correctAnswer);
  console.log("QUESTION OBJECT:", question);

  const isFunctionalWriting = functionalWritingTypes.includes(
    question.questionTypeCode ?? "",
  );

  // Functional writing: structured activity JSON is in CorrectAnswer.
  // Other question types: continue using QuestionDataJson.
  const data = parseQuestionData(
    isFunctionalWriting
      ? question.correctAnswer
      : question.questionDataJson,
  );

  // Functional writing: topic/reference strings are in QuestionDataJson.
  // Other question types: continue using CorrectAnswer.
  const correctAnswers = parseCorrectAnswers(
    isFunctionalWriting
      ? question.questionDataJson
      : question.correctAnswer,
  );

  console.log("PARSED QUESTION DATA:", data);
  console.log("PARSED CORRECT ANSWERS:", correctAnswers);

  const Component = resolveQuestionComponent(question.rendererKey);

  if (Component) {
    const wrapperClassName = [
      "worksheet-question-renderer",
      question.cssClass,
    ]
      .filter(Boolean)
      .join(" ");

    return (
      <div className={wrapperClassName}>
        <Component
          question={question}
          data={data}
          showAnswers={showAnswers}
          userAnswer={userAnswer}
          onAnswerChange={onAnswerChange}
          correctAnswers={correctAnswers}
        />
      </div>
    );
  }

  return (
    <div className="rendererFallbackCard">
      <div className="rendererFallbackTitle">
        <AlertCircle size={20} />
        <span>Unresolved Question Renderer</span>
      </div>

      <p className="generated-question-renderer__hint">
        No frontend component found matching the backend-provided renderer key
        convention.
      </p>

      <div className="rendererFallbackDetails">
        <span className="rendererFallbackLabel">Question Type ID:</span>
        <span className="rendererFallbackValue">
          {question.questionTypeId}
        </span>

        <span className="rendererFallbackLabel">Question Type Code:</span>
        <span className="rendererFallbackValue">
          {question.questionTypeCode || "(none)"}
        </span>

        <span className="rendererFallbackLabel">Question Type Name:</span>
        <span className="rendererFallbackValue">
          {question.questionTypeName || "(none)"}
        </span>

        <span className="rendererFallbackLabel">Renderer Key:</span>
        <span className="rendererFallbackValue">
          {question.rendererKey || "(none)"}
        </span>
      </div>
    </div>
  );
}