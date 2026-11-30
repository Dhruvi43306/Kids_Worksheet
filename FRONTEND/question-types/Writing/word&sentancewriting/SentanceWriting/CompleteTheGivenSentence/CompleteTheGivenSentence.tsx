"use client";

import "@/styles/worksheet.css"
export default function CompleteTheGivenSentence({
    data
}: {
    data: any;
}) {
    const items = data?.items ?? [];

    return (
        <div className="ctgs-container">
            <h2 className="ctgs-title">
                Complete the Sentences
            </h2>

            <p className="ctgs-instruction">
                Complete each sentence in your own words.
            </p>

            <div className="ctgs-list">
                {items.map((item: any, index: number) => (
                    <div className="ctgs-card" key={index}>
                        <div className="ctgs-number">
                            {index + 1}.
                        </div>

                        {item.picture && (
                            <div className="ctgs-picture">
                                {item.picture}
                            </div>
                        )}

                        <div className="ctgs-starter">
                            {item.sentenceStarter}
                        </div>

                        <div className="ctgs-lines">
                            {Array.from({
                                length: item.writingLines ?? 2
                            }).map((_, i) => (
                                <div
                                    className="ctgs-line"
                                    key={i}
                                />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}