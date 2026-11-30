"use client";

import "@/styles/worksheet.css"

export default function WriteSentenceAboutObject({
    data
}: {
    data: any;
}) {
    const items = data?.items ?? [];

    return (
        <div className="wsao-container">
            <h2 className="wsao-title">
                Write a Sentence About the Object
            </h2>

            <p className="wsao-instruction">
                Look at each object and write a sentence about it.
            </p>

            <div className="wsao-grid">
                {items.map((item: any, index: number) => (
                    <div className="wsao-card" key={index}>
                        <div className="wsao-number">
                            {index + 1}.
                        </div>

                        <div className="wsao-picture">
                            {item.picture}
                        </div>

                        <div className="wsao-object">
                            {item.objectName}
                        </div>

                        <div className="wsao-prompt">
                            {item.prompt}
                        </div>

                        <div className="wsao-lines">
                            {Array.from({
                                length: item.writingLines ?? 2
                            }).map((_, i) => (
                                <div
                                    className="wsao-line"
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