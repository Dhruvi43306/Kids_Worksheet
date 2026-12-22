// import Link from "next/link";
// import { ArrowLeft } from "lucide-react";

// import Navbar from "@/app/components/Navbar";
// import Footer from "@/app/components/Footer";
// import WorksheetCard from "@/app/components/WorksheetCard";

// import type { WorksheetTopic } from "@/app/worksheets/types";

// import "@/app/index.css";
// import "@/app/components/components.css";

// const API_URL = process.env.NEXT_PUBLIC_API_URL;

// // Render this page dynamically on the server
// export const dynamic = "force-dynamic";

// export default async function MathPage() {
//   let topics: WorksheetTopic[] = [];
//   let error = "";

//   try {
//     if (!API_URL) {
//       throw new Error("API URL is not configured.");
//     }

//     const url =
//       `${API_URL.replace(/\/$/, "")}/api/WorkSheetTopic/subject/math`;

//     const response = await fetch(url, {
//       method: "GET",
//       cache: "no-store",
//       headers: {
//         Accept: "application/json",
//       },
//       signal: AbortSignal.timeout(20000),
//     });

//     if (!response.ok) {
//       const errorText = await response.text();

//       console.error("Math API request failed:", {
//         url,
//         status: response.status,
//         headers: Object.fromEntries(
//           response.headers.entries()
//         ),
//         response: errorText,
//         timestamp: new Date().toISOString(),
//       });

//       throw new Error(
//         `API returned ${response.status}`
//       );
//     }

//     const result = await response.json();

//     if (!result.success || !Array.isArray(result.data)) {
//       throw new Error("Invalid API response.");
//     }

//     topics = result.data;

//     console.log("Math topics loaded:", topics.length);

//   } catch (err) {
//     console.error("Math page error:", err);

//     error =
//       "Unable to load Math topics. Please try again later.";
//   }

//   return (
//     <div className="catpage-wrapper">
//       <Navbar />

//       <main
//         className="catpage math-page"
//         style={
//           {
//             "--cat-color": "#3B82F6",
//           } as React.CSSProperties
//         }
//       >
//         {/* Hero Section */}
//         <section className="catpage__hero">
//           <div
//             className="catpage__hero-ambient catpage__hero-ambient--1"
//             aria-hidden="true"
//           />

//           <div
//             className="catpage__hero-ambient catpage__hero-ambient--2"
//             aria-hidden="true"
//           />

//           <div className="container catpage__hero-inner">
//             <Link href="/" className="catpage__back">
//               <ArrowLeft size={16} />
//               <span>Back to Home</span>
//             </Link>

//             <div className="catpage__hero-content">
//               <div className="catpage__icon-wrap">
//                 <span className="catpage__icon">
//                   🔢
//                 </span>
//               </div>

//               <div>
//                 <span className="catpage__eyebrow">
//                   Subject • Mathematics
//                 </span>

//                 <h1 className="catpage__title">
//                   Choose a Math Worksheet
//                 </h1>

//                 <p className="catpage__desc">
//                   Select a math topic below to customize
//                   difficulty, pick question styles, and
//                   generate clean print-ready worksheets
//                   in seconds.
//                 </p>
//               </div>
//             </div>
//           </div>
//         </section>

//         {/* Topics Section */}
//         <section className="catpage__topics container">
//           <div className="catpage__topics-header">
//             <div>
//               <h2 className="catpage__topics-title">
//                 Math Practice Topics
//               </h2>
//             </div>
//           </div>

//           <div className="worksheets-grid">
//             {error ? (
//               <div role="alert">
//                 <p>{error}</p>

//                 <Link href="/math" prefetch={false}>
//                   Try again
//                 </Link>
//               </div>
//             ) : topics.length === 0 ? (
//               <p>No Math topics available.</p>
//             ) : (
//               topics.map((topic, i) => (
//                 <WorksheetCard
//                   key={topic.topicId}
//                   worksheet={topic}
//                   subjectSlug="math"
//                   index={i}
//                 />
//               ))
//             )}
//           </div>
//         </section>
//       </main>

//       <Footer />
//     </div>
//   );
// }

// // import Link from "next/link";
// // import { ArrowLeft } from "lucide-react";

// // import Navbar from "@/app/components/Navbar";
// // import Footer from "@/app/components/Footer";
// // import WorksheetCard from "@/app/components/WorksheetCard";
// // import { getMathTopics } from "@/app/services/getMathTopics";

// // import "@/app/index.css";
// // import "@/app/components/components.css";

// // export const revalidate = 300;

// // export default async function MathPage() {
// //   const topics = await getMathTopics();

// //   return (
// //     <div className="catpage-wrapper">
// //       <Navbar />

// //       <main
// //         className="catpage math-page"
// //         style={{ "--cat-color": "#3B82F6" } as React.CSSProperties}
// //       >
// //         <section className="catpage__hero">
// //           <div
// //             className="catpage__hero-ambient catpage__hero-ambient--1"
// //             aria-hidden="true"
// //           />

// //           <div
// //             className="catpage__hero-ambient catpage__hero-ambient--2"
// //             aria-hidden="true"
// //           />

// //           <div className="container catpage__hero-inner">
// //             <Link href="/" className="catpage__back">
// //               <ArrowLeft size={16} />
// //               <span>Back to Home</span>
// //             </Link>

// //             <div className="catpage__hero-content">
// //               <div className="catpage__icon-wrap">
// //                 <span className="catpage__icon">🔢</span>
// //               </div>

// //               <div>
// //                 <span className="catpage__eyebrow">
// //                   Subject • Mathematics
// //                 </span>

// //                 <h1 className="catpage__title">
// //                   Choose a Math Worksheet
// //                 </h1>

// //                 <p className="catpage__desc">
// //                   Select a math topic below to customize difficulty,
// //                   pick question styles, and generate clean print-ready
// //                   worksheets in seconds.
// //                 </p>
// //               </div>
// //             </div>
// //           </div>
// //         </section>

// //         <section className="catpage__topics container">
// //           <div className="catpage__topics-header">
// //             <div>
// //               <h2 className="catpage__topics-title">
// //                 Math Practice Topics
// //               </h2>
// //             </div>
// //           </div>

// //           <div className="worksheets-grid">
// //             {topics.length === 0 ? (
// //               <p>No Math topics available.</p>
// //             ) : (
// //               topics.map((topic, index) => (
// //                 <WorksheetCard
// //                   key={topic.topicId}
// //                   worksheet={topic}
// //                   subjectSlug="math"
// //                   index={index}
// //                 />
// //               ))
// //             )}
// //           </div>
// //         </section>
// //       </main>

// //       <Footer />
// //     </div>
// //   );
// // }