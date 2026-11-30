"use client";

import "@/styles/worksheet.css";

export default function CompleteMissingWordsInSentences({
    data
}: {
    data: any
}) {
    const items = data?.items ?? [];

    return (
        <div className="cmws-container">
            <h2 className="cmws-title">Complete the Sentences</h2>

            <p className="cmws-instruction">
                Fill in the missing words to complete each sentence.
            </p>

            <div className="cmws-list">
                {items.map((item: any, index: number) => (
                    <div className="cmws-item" key={index}>
                        <div className="cmws-number">
                            {index + 1}.
                        </div>

                        <div className="cmws-sentence">
                            {item.incompleteSentence}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}