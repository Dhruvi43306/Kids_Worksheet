"use client";

import "@/styles/worksheet.css";

export default function CompletePictureDscription({
    data
}: {
    data: any;
}) {
    const items = data?.items ?? [];

    return (
        <div className="cpd-container">
            <h2 className="cpd-title">
                Complete the Picture Description
            </h2>

            <p className="cpd-instruction">
                Complete each sentence to describe the picture.
            </p>

            <div className="cpd-grid">
                {items.map((item: any, index: number) => (
                    <div className="cpd-card" key={index}>
                        <div className="cpd-number">{index + 1}.</div>

                        <div className="cpd-picture">
                            {item.picture}
                        </div>

                        {item.showGuide && item.sentenceStarters?.length > 0 && (
                            <div className="cpd-starters">
                                {item.sentenceStarters.map(
                                    (starter: string, i: number) => (
                                        <div className="cpd-starter" key={i}>
                                            {starter}
                                        </div>
                                    )
                                )}
                            </div>
                        )}

                        <div className="cpd-lines">
                            {Array.from({
                                length: item.writingLines ?? 3
                            }).map((_, i) => (
                                <div className="cpd-line" key={i} />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}