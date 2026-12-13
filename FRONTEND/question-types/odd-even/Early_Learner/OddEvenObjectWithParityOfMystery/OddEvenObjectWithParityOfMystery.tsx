
"use client";

import React from "react";
import "@/styles/worksheet.css";

interface OddEvenQuestion {
  questionNumber?: number;
  text?: string;
  questionDataJson?: string | Record<string, any>;
  correctAnswer?: string;
}

interface MysteryData {
  renderKey?: string;
  questionType?: string;
  title?: string;
  questionText?: string;
  objectName?: string;
  objectIcon?: string;

  basketACount?: number;
  basketBCount?: number;
  moveCount?: number;
  fromBasket?: string;
  toBasket?: string;

  totalObjectCount?: number;
  groupSize?: number;

  objectCount?: number;
  targetParity?: string;

  totalCount?: number;
  visibleCount?: number;

  options?: (string | number)[];
  answerMode?: string;
  answerType?: string;
}

interface Props {
  question: OddEvenQuestion;
  userAnswer?: string;
  onAnswerChange: (answer: string) => void;
  correctAnswers?: boolean;
  showAnswers?: boolean;
}

const getArray = (count: number) =>
  Array.from({ length: Math.max(0, count) }, (_, i) => i);

export default function OddEvenObjectWithParityOfMystery({
  question,
  userAnswer = "",
  onAnswerChange,
  showAnswers = false,
}: Props) {
  let data: MysteryData = {};

  try {
    data =
      typeof question.questionDataJson === "string"
        ? JSON.parse(question.questionDataJson)
        : question.questionDataJson || {};
  } catch {
    data = {};
  }

  const code = (data.questionType || "").toUpperCase();

  const options = data.options?.length
    ? data.options
    : [];

  const correctAnswer = String(question.correctAnswer ?? "");
  const selectedAnswer = String(userAnswer);

  const isCorrect =
    selectedAnswer !== "" &&
    selectedAnswer === correctAnswer;

  const objectIcon = data.objectIcon || "⭐";

  const objectName = data.objectName || "objects";

  const questionText =
    data.questionText ||
    question.text ||
    "Solve the odd and even challenge.";

  const renderOption = (option: string | number) => {
    const value = String(option);
    const selected = selectedAnswer === value;
    const correct = value === correctAnswer;

    let className = "oep-option";

    if (selected) className += " oep-option-selected";

    if (showAnswers && correct) {
      className += " oep-option-correct";
    }

    if (showAnswers && selected && !correct) {
      className += " oep-option-wrong";
    }

    return (
      <button
        key={value}
        type="button"
        className={className}
        onClick={() => onAnswerChange(value)}
        aria-pressed={selected}
      >
        <span className="oep-option-radio">
          {selected && <span />}
        </span>

        <span className="oep-option-value">{value}</span>

        {showAnswers && correct && (
          <span className="oep-option-status">✓</span>
        )}
      </button>
    );
  };

  const renderFeedback = () => {
    if (!showAnswers) return null;

    return (
      <div
        className={`oep-feedback ${
          isCorrect
            ? "oep-feedback-success"
            : "oep-feedback-error"
        }`}
      >
        {isCorrect
          ? "🎉 Excellent! You solved the mystery correctly!"
          : `💡 Correct answer: ${correctAnswer}`}
      </div>
    );
  };

  // ==========================================
  // 1. OBJECT TRANSFER CHALLENGE
  // ==========================================

  const renderObjectTransfer = () => {
    const basketA = data.basketACount ?? 0;
    const basketB = data.basketBCount ?? 0;
    const moveCount = data.moveCount ?? 1;

    const afterA = Math.max(0, basketA - moveCount);
    const afterB = basketB + moveCount;

    return (
      <div className="oep-game oep-transfer">

        {/* <div className="oep-instruction-banner">
          <span className="oep-banner-icon">🧺</span>
          <div>
            <strong>Move the object!</strong>
            <p>
              Move {moveCount} {objectName} from Basket A to Basket B.
              Then find the parity of both baskets.
            </p>
          </div>
        </div> */}

        <div className="oep-transfer-stage">

          <div className="oep-basket-area">

            <div className="oep-basket-card">
              <span className="oep-basket-label">BASKET A</span>

              <div className="oep-basket-objects">
                {getArray(basketA).map((_, i) => (
                  <span key={i} className="oep-transfer-object">
                    {objectIcon}
                  </span>
                ))}
              </div>

              <span className="oep-basket-count">
                {basketA} {objectName}
              </span>
            </div>

            <div className="oep-move-indicator">
              <span className="oep-move-object">
                {objectIcon}
              </span>
              <span className="oep-move-arrow">→</span>
              <span className="oep-move-label">
                MOVE {moveCount}
              </span>
            </div>

            <div className="oep-basket-card">
              <span className="oep-basket-label">BASKET B</span>

              <div className="oep-basket-objects">
                {getArray(basketB).map((_, i) => (
                  <span key={i} className="oep-transfer-object">
                    {objectIcon}
                  </span>
                ))}
              </div>

              <span className="oep-basket-count">
                {basketB} {objectName}
              </span>
            </div>

          </div>

          <div className="oep-after-move">
            <div className="oep-after-heading">
              <span>✨</span>
              <strong>After moving one object</strong>
            </div>

            <div className="oep-result-baskets">

              <div className="oep-result-basket">
                <span className="oep-result-label">Basket A</span>

                <div className="oep-result-icons">
                  {getArray(afterA).map((_, i) => (
                    <span key={i}>{objectIcon}</span>
                  ))}
                </div>

                <strong>{afterA} objects</strong>
              </div>

              <div className="oep-result-basket">
                <span className="oep-result-label">Basket B</span>

                <div className="oep-result-icons">
                  {getArray(afterB).map((_, i) => (
                    <span key={i}>{objectIcon}</span>
                  ))}
                </div>

                <strong>{afterB} objects</strong>
              </div>

            </div>
          </div>

        </div>

        <div className="oep-answer-question">
          <h3>What are the parities of both baskets afterward?</h3>
          <p>Choose the correct combination.</p>
        </div>

        <div className="oep-options oep-options-grid">
          {options.map(renderOption)}
        </div>

      </div>
    );
  };

  // ==========================================
  // 2. OBJECT PACKING REMAINDER CHALLENGE
  // ==========================================

  const renderPackingRemainder = () => {
    const total = data.totalObjectCount ?? 0;
    const groupSize = data.groupSize ?? 3;

    const fullGroups = Math.floor(total / groupSize);
    const remainder = total % groupSize;

    return (
      <div className="oep-game oep-packing">

        {/* <div className="oep-instruction-banner oep-packing-banner">
          <span className="oep-banner-icon">📦</span>
          <div>
            <strong>Pack the objects!</strong>
            <p>
              Put {groupSize} {objectName} into each box.
              Find out what is left over.
            </p>
          </div>
        </div> */}

        <div className="oep-packing-stage">

          <div className="oep-packing-total">
            <span className="oep-packing-total-icon">
              {objectIcon}
            </span>
            <div>
              <strong>{total} {objectName}</strong>
              <span>Total objects to pack</span>
            </div>
          </div>

          <div className="oep-boxes-area">
            <span className="oep-section-label">
              📦 FULL BOXES
            </span>

            <div className="oep-boxes-grid">
              {getArray(fullGroups).map((_, groupIndex) => (
                <div className="oep-packing-box" key={groupIndex}>
                  <div className="oep-box-objects">
                    {getArray(groupSize).map((_, itemIndex) => (
                      <span key={itemIndex}>{objectIcon}</span>
                    ))}
                  </div>
                  <span className="oep-box-number">
                    Box {groupIndex + 1}
                  </span>
                </div>
              ))}
            </div>

            {fullGroups === 0 && (
              <div className="oep-empty-box-message">
                No full boxes yet!
              </div>
            )}
          </div>

          {/* <div className="oep-leftover-area"> */}
            {/* <div className="oep-leftover-heading">
              <span>✨</span>
              <strong>Objects left over</strong>
            </div> */}

            {/* <div className="oep-leftover-objects">
              {getArray(remainder).map((_, i) => (
                <span key={i}>{objectIcon}</span>
              ))}

              {remainder === 0 && (
                <span className="oep-no-leftover">
                  Nothing left over!
                </span>
              )}
            </div> */}
          {/* </div> */}

        </div>

        <div className="oep-answer-question">
          <h3>How many objects will be left over, and are they odd or even?</h3>
          <p>Choose the correct remainder and its parity.</p>
        </div>

        <div className="oep-options oep-options-grid">
          {options.map(renderOption)}
        </div>

      </div>
    );
  };

  // ==========================================
  // 3. OBJECT REMOVAL TARGET CHALLENGE
  // ==========================================

  const renderRemovalTarget = () => {
    const total = data.objectCount ?? 0;

    return (
      <div className="oep-game oep-removal">

        {/* <div className="oep-instruction-banner oep-removal-banner">
          <span className="oep-banner-icon">🍎</span>
          <div>
            <strong>Make the number even!</strong>
            <p>
              Remove some apples from the basket so that
              the remaining number is even.
            </p>
          </div>
        </div> */}

        <div className="oep-removal-stage">

          <div className="oep-removal-basket">

            <div className="oep-removal-top">
              <span>🧺 APPLE BASKET</span>
              <span className="oep-removal-total">
                {total} Apples
              </span>
            </div>

            <div className="oep-removal-grid">
              {getArray(total).map((_, i) => (
                <div className="oep-removal-apple" key={i}>
                  <span>🍎</span>
                </div>
              ))}
            </div>

          </div>

          {/* <div className="oep-target-card">
            <span className="oep-target-icon">🎯</span>

            <div>
              <strong>YOUR TARGET</strong>
              <p>Leave an EVEN number of apples.</p>
            </div>

            <span className="oep-target-symbol">EVEN</span>
          </div> */}

        </div>

        <div className="oep-answer-question">
          <h3>How many apples should you remove?</h3>
          <p>Choose the correct number.</p>
        </div>

        <div className="oep-options oep-options-grid">
          {options.map(renderOption)}
        </div>

      </div>
    );
  };

  // ==========================================
  // 4. HIDDEN OBJECT PARITY CHALLENGE
  // ==========================================

  const renderHiddenObject = () => {
    const total = data.totalCount ?? 0;
    const visible = data.visibleCount ?? 0;
    const hidden = Math.max(0, total - visible);

    return (
      <div className="oep-game oep-hidden">

        {/* <div className="oep-instruction-banner oep-hidden-banner">
          <span className="oep-banner-icon">🔍</span>
          <div>
            <strong>Find the hidden objects!</strong>
            <p>
              Some counters are visible, while the rest
              are hiding. Discover their parity.
            </p>
          </div>
        </div> */}

        <div className="oep-hidden-stage">
{/* 
          <div className="oep-hidden-total">
            <span>🔵</span>
            <div>
              <strong>{total} counters altogether</strong>
              <p>The total number of counters</p>
            </div>
          </div> */}

          <div className="oep-hidden-groups">

            <div className="oep-visible-area">
              <div className="oep-hidden-section-heading">
                <strong>👀 VISIBLE COUNTERS</strong>
                <span>{visible} visible</span>
              </div>

              <div className="oep-visible-objects">
                {getArray(visible).map((_, i) => (
                  <span key={i}>{objectIcon}</span>
                ))}
              </div>
            </div>

            <div className="oep-mystery-area">
              <div className="oep-hidden-section-heading">
                <strong>🤫 HIDDEN COUNTERS</strong>
                <span>Secret!</span>
              </div>

              <div className="oep-mystery-bag">
                <span className="oep-mystery-lock">?</span>
                <span className="oep-mystery-bag-icon">🎁</span>
                <span className="oep-mystery-caption">
                  Mystery objects
                </span>
              </div>
            </div>

          </div>

          <div className="oep-hidden-hint">
            💡 Hint: Total counters − visible counters = hidden counters.
          </div>

        </div>

        <div className="oep-answer-question">
          <h3>Are the hidden counters Odd or Even?</h3>
          <p>Think carefully and solve the mystery!</p>
        </div>

        <div className="oep-options oep-options-grid">
          {options.map(renderOption)}
        </div>

      </div>
    );
  };

  // ==========================================
  // MAIN RENDERER
  // ==========================================

  const renderChallenge = () => {
    switch (code) {
      case "ODD_EVEN_OBJECT_TRANSFER":
        return renderObjectTransfer();

      case "ODD_EVEN_OBJECT_PACKING_REMAINDER":
        return renderPackingRemainder();

      case "ODD_EVEN_OBJECT_REMOVAL_TARGET":
        return renderRemovalTarget();

      case "ODD_EVEN_HIDDEN_OBJECT_PARITY":
        return renderHiddenObject();

      default:
        return (
          <div className="oep-unsupported">
            Unsupported Odd/Even question type: {code || "Unknown"}
          </div>
        );
    }
  };

  return (
    <div className="oep-question">

      {/* <div className="oep-header">
        <div className="oep-header-icon">🧩</div>

        <div className="oep-header-content">
          <span className="oep-header-category">
            ODD & EVEN MYSTERY
          </span>

          <h2>{data.title || "Object Parity Challenge"}</h2>
        </div>

        <span className="oep-header-badge">
          ⭐ Challenge
        </span>
      </div> */}

      <div className="oep-question-prompt">
        <span className="oep-prompt-number">
          Q{question.questionNumber ?? 1}
        </span>

        <p>{questionText}</p>
      </div>

      {renderChallenge()}

      {renderFeedback()}

    </div>
  );
}
