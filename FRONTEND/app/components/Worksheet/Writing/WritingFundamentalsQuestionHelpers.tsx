
export interface WritingFundamentalsData {
    renderKey: string;
    questionType: string;
    instruction?: string;

    letters?: string[];
    sequence?: string[];
    missingPositions?: number[];

    words?: {
        visualType: string;
        word: string;
        icon: string;
        answerLength?: number;
    }[];

    pictures?: {
        visualType: string;
        word: string;
        icon: string;
        answerLength?: number;
    }[];

    showTracingGuide?: boolean;
    showLetterHint?: boolean;
    showAlphabetHint?: boolean;
    showCaseHint?: boolean;
    showWordGuide?: boolean;
}

export interface WritingFundamentalsProps {
    question: any;
    data: WritingFundamentalsData;
    userAnswer?: any;
    showAnswers?: boolean;
    onAnswerChange: (answer: string) => void;
    correctAnswers?: string[];
}

export const parseWritingAnswer = (value: any): string[] => {
    if (Array.isArray(value)) {
        return value.map(item => String(item).trim());
    }

    if (typeof value === "string" && value.trim()) {
        return value.split(",").map(item => item.trim());
    }

    return [];
};

export const getWritingCorrectAnswers = (
    props: WritingFundamentalsProps
): string[] => {
    const suppliedAnswers = props.correctAnswers;

    if (Array.isArray(suppliedAnswers) && suppliedAnswers.length > 0) {
        // Support both ["dog", "map", "box"]
        // and ["dog, map, box"].
        if (suppliedAnswers.length === 1) {
            return parseWritingAnswer(suppliedAnswers[0]);
        }

        return suppliedAnswers.map(answer => String(answer).trim());
    }

    return parseWritingAnswer(props.question?.correctAnswer);
};

export const updateWritingAnswer = (
    answers: string[],
    index: number,
    value: string,
    onAnswerChange: (answer: string) => void,
    maxLength: number = 1
) => {
    const updated = [...answers];

    updated[index] = value.toLowerCase().slice(0, maxLength);

    onAnswerChange(updated.join(","));
};
