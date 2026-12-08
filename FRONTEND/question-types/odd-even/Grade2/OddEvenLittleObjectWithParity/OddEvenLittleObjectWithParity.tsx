
"use client";

import React, { useEffect, useMemo, useState } from "react";
import "@/styles/worksheet.css";

interface ShapeItem {
  name?: string;
  shapeType?: string;
}

interface ShapeParityData {
  renderKey?: string;
  questionType?: string;
  title?: string;
  shapes?: ShapeItem[];
  shapeCount?: number;
  options?: string[];
  answerMode?: string;
  answerType?: string;
}

interface WorksheetQuestion {
  QuestionNumber?: number;
  questionNumber?: number;
  QuestionText?: string;
  questionText?: string;
  QuestionDataJson?: string;
  questionDataJson?: string;
  CorrectAnswer?: string;
  correctAnswer?: string;
  questionData?: ShapeParityData;
  data?: ShapeParityData;
}

interface OddEvenLittleObjectWithParityProps {
  question?: WorksheetQuestion;
  questionData?: ShapeParityData;
  data?: ShapeParityData;
  showAnswers?: boolean;
  onAnswerChange?: (...args: any[]) => void;
  selectedAnswer?: string;
}

const parseQuestionData = (
  question?: WorksheetQuestion,
  suppliedData?: ShapeParityData,
  data?: ShapeParityData
): ShapeParityData => {
  if (suppliedData) return suppliedData;
  if (data) return data;
  if (question?.questionData) return question.questionData;
  if (question?.data) return question.data;

  const json =
    question?.QuestionDataJson ?? question?.questionDataJson;

  if (typeof json === "string") {
    try {
      return JSON.parse(json) as ShapeParityData;
    } catch {
      console.error("Invalid Shape Corner Parity QuestionDataJson.");
    }
  }

  return {};
};

const normalizeShapeType = (shape: ShapeItem): string => {
  const value = (shape.shapeType || shape.name || "")
    .toLowerCase()
    .replace(/\s+/g, "");

  const supportedShapes = [
    "triangle",
    "square",
    "rectangle",
    "pentagon",
    "hexagon",
  ];

  return supportedShapes.includes(value) ? value : "";
};

const OddEvenLittleObjectWithParity: React.FC<
  OddEvenLittleObjectWithParityProps
> = ({
  question,
  questionData,
  data,
  showAnswers = false,
  onAnswerChange,
  selectedAnswer,
}) => {
  const questionDetails = useMemo(
    () => parseQuestionData(question, questionData, data),
    [question, questionData, data]
  );

  const shapes = questionDetails.shapes ?? [];
  const options = questionDetails.options?.length
    ? questionDetails.options
    : ["Odd", "Even"];

  const correctAnswer =
    question?.CorrectAnswer ?? question?.correctAnswer ?? "";

  const questionNumber =
    question?.QuestionNumber ?? question?.questionNumber;

  const [answer, setAnswer] = useState(selectedAnswer ?? "");

  useEffect(() => {
    setAnswer(selectedAnswer ?? "");
  }, [selectedAnswer, questionNumber, questionDetails]);

  const handleAnswerSelect = (value: string) => {
    if (showAnswers) return;

    setAnswer(value);
    onAnswerChange?.(value);
  };

  const isCorrect =
    showAnswers &&
    answer.trim().toLowerCase() === correctAnswer.trim().toLowerCase();

  const isIncorrect =
    showAnswers &&
    answer.length > 0 &&
    answer.trim().toLowerCase() !== correctAnswer.trim().toLowerCase();

  return (
    <section className="shape-parity-question">
      <div className="shape-parity-heading">
        <h3 className="shape-parity-title">
          {questionDetails.title || "Shape Corner Parity"}
        </h3>

        <p className="shape-parity-instruction">
          {question?.QuestionText ||
            question?.questionText ||
            "Count all the corners of the shapes. Is the total number of corners odd or even?"}
        </p>
      </div>

      <div className="shape-parity-display">
        {shapes.length > 0 ? (
          shapes.map((shape, index) => {
            const shapeType = normalizeShapeType(shape);

            return (
              <div
                className="shape-parity-item"
                key={`${shapeType}-${index}`}
              >
                {shapeType ? (
                  <div
                    className={`shape-parity-visual shape-parity-${shapeType}`}
                    role="img"
                    aria-label={shape.name || shapeType}
                  />
                ) : (
                  <div className="shape-parity-invalid">
                    Unsupported shape
                  </div>
                )}

                <span className="shape-parity-shape-name">
                  {shape.name || shapeType}
                </span>
              </div>
            );
          })
        ) : (
          <p className="shape-parity-empty">
            No shapes were provided by the worksheet generator.
          </p>
        )}
      </div>

      <p className="shape-parity-count">
        Shapes shown: {shapes.length}
      </p>

      <div className="shape-parity-answer-section">
        <p className="shape-parity-answer-title">
          Is the total number of corners odd or even?
        </p>

        <div className="shape-parity-options">
          {options.map((option) => (
            <button
              key={option}
              type="button"
              className={`shape-parity-option ${
                answer === option ? "shape-parity-option-selected" : ""
              } ${
                showAnswers && option === correctAnswer
                  ? "shape-parity-option-correct"
                  : ""
              }`}
              onClick={() => handleAnswerSelect(option)}
              disabled={showAnswers || shapes.length === 0}
              aria-pressed={answer === option}
            >
              {option}
            </button>
          ))}
        </div>
      </div>

      {showAnswers && (
        <div
          className={`shape-parity-feedback ${
            isCorrect
              ? "shape-parity-feedback-correct"
              : "shape-parity-feedback-answer"
          }`}
          role="status"
        >
          {answer.length === 0 ? (
            <>
              Correct answer: <strong>{correctAnswer}</strong>
            </>
          ) : isIncorrect ? (
            <>
              Your answer: <strong>{answer}</strong>
              <span>
                Correct answer: <strong>{correctAnswer}</strong>
              </span>
            </>
          ) : (
            <strong>Correct! Well done!</strong>
          )}
        </div>
      )}
    </section>
  );
};

export default OddEvenLittleObjectWithParity;
