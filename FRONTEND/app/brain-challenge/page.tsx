import Navbar from "../components/Navbar";
import BrainChallenges from "./BrainChallenges";

export default function BrainChallengesPage() {
  // Replace these with values from your existing authenticated child profile.
  const childId = "YOUR_AUTHENTICATED_CHILD_ID";
  const childName = "YOUR_CHILD_NAME";
  return (
    <BrainChallenges
      childId={childId}
      childName={childName}
    />
  );
}