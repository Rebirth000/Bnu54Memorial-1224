// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue.Editor
{














    internal static partial class FaceCueExplainerDefaults
    {



        internal static List<ExplainerEntry> BuildSeedEntries()
        {
            var list = new List<ExplainerEntry>(64);



            Def(list, "LANG", "Language Spans",
@"Stretches of the clip spoken in a language or dialect other than its own. The faded band running the whole length is the clip's own language, and each span paints over it as a solid block labelled with its language.

## Where they come from

Language tags in the transcript, each written as the language's English name:

```
Hello, and <French>bonjour mon ami</French>, welcome.
Pues <Spanish dialect=Spain>vale, hasta luego</Spanish>.
```

A tag for a language spoken in more than one dialect can also name the dialect, and a span the bake writes in such a language shows its dialect beside the language. A bake marks a stretch of the clip's own language only where it is in a dialect other than the clip's, as in the second example, a passage in the Spanish of Spain inside a Latin American Spanish line.

The Recognize Speech tab in Speech Production Tools can listen for a change of language and write these tags for you. What the bake does about a span in another language is the Handling choice in the Cue Baker's Recognizer section. See Transcript Tags in the documentation.

## Editing

Right-click the empty band to add a span, or a span to edit or delete it. Drag either edge to retime it. Spans never overlap, so an edge stops against its neighbour. The picker on the left sets the language a new span starts with, and the row's Settings menu holds its fade, the length of a new span and the colours.

Spans are carried into the cue file whether or not the bake acted on them, so this row shows where they are either way. The performance does not read them, and editing them here re-bakes nothing.");

            Def(list, "CO", "Cognitive Events",
@"Moments where something is going on inside the character. Each is a line at its moment, with a block behind it for how long it lasts, coloured by its kind. There are three kinds:

- **Thinking**: concentrating, or reaching for a word or an idea.
- **Agitation**: wound up the unpleasant way, anxious, afraid or angry.
- **Excitement**: wound up the pleasant way, eager or delighted.

## What they do

Today they reach the eyes. A Thinking moment slows the blinking, the way it does in someone concentrating, and widens the pupils. Agitation and Excitement quicken the blinking and widen the pupils too. Each eases in and out over the event rather than switching at its edges, and each is tunable on the Eyes driver.

Thinking is built on research into why people break eye contact while they talk (Andrist, Mutlu and Gleicher, 2013). Looking away while thinking is planned, and events you mark now carry forward to it.

## Where they come from

Cognitive tags in the transcript, each with a short form:

```
I think it was, <Thi>what was it called</Thi>, the blue one.

<Thinking>    or  <Thi>
<Agitation>   or  <Agi>
<Excitement>  or  <Exc>
```

See Transcript Tags in the documentation.

## Editing

Right-click the empty row to add an event, or an event to edit it, delete it or change its kind. Drag the line or the block to retime it. The picker on the left sets the kind a new event starts as, and each starts at a typical length for its kind. Edits are saved with the clip and reach the performance without a re-bake.");

            Def(list, "AUD", "Audio Waveform",
@"The sound itself, drawn across the clip. Click anywhere on it to move the playhead there.

It is the row you find your place by. Everything else lines up against it, so a cue that looks wrong against the waveform usually is wrong, and a silence with cues in it is worth a second look.");

            Def(list, "EMC", "Emotion Cues",
@"The emotions authored along the clip. Each is drawn as a trapezoid with five points: where it starts, how fast it comes up, how long it holds, how fast it goes, and where it ends. Its height is its intensity.

Nothing here is inferred. An emotion comes from a tag in the transcript, from this row, from a Timeline track or from your own code, and FaceCue never guesses a feeling from the sound of a voice.

## Reading it

Hover an emotion for the whole of it: its strength, its timings, and the expressions it becomes on this character with the weight each one carries. **Emotions Timing** and **Expressions** in the row header switch between the emotion as you authored it and the expressions it resolves into, or draw the two together.

## Editing

The handles start locked, so a click scrubs the timeline instead of catching one. Turn **Lock Handles** off in the row's Settings menu to drag them, each on its own, and hold Shift for fine control. Double-click an emotion to set exact numbers, or to change which emotion it is.");



            Def(list, "0W-words", "Words",
@"What was said, one bar per word with the word written across it. The quiet stretches between words sit as dimmer empty bars.

It answers the first question to ask when a line looks wrong: did the recognizer hear the right words at all? If this row says something the actor did not say, the problem is upstream of anything in this window, and the fix is to give the baker a transcript so it does not have to guess.

Needs a clip baked with word data. Without it, the row shows a placeholder.");

            Def(list, "0A-letters", "Letters",
@"The piece of spelling each cue came from, so night shows as n, i and ght over the three cues that make it.

Read with Words above it, it tells you what was said and how it was broken up. Needs a clip baked with letter data. Without it, the row shows a placeholder.");

            Def(list, "0A2-ipa", "IPA",
@"The exact phoneme in each cue, written in the International Phonetic Alphabet, like /k/, /ɑː/ or /ʃ/. It is finer than the family or the mouth shape the other rows show, and it is there for reference.

Needs a clip baked with IPA data.");

            Def(list, "0L-syll", "Syllables",
@"How the phonemes group into syllables, the parts a word breaks into as you say it, like ba-na-na. Each syllable is built around one vowel, its nucleus.

Each band is one syllable, with neighbours in alternating colours so the breaks stand out. The gold mark under a band is its vowel, and a heavier gold mark, when lengthening was baked, means the syllable was drawn out before a pause. Gaps carry no syllable. Hover a band for its details.");

            Def(list, "0N-secondary", "Secondary Articulation",
@"What a cue carries on top of its base mouth shape. Most phonemes are made one way, but some add a second gesture while the first is still happening, shaped by the phonemes around them and by the language. The base shape decides most of what you see, and this colours it. It is the bottom stripe on the Visemes row, given room to read.

- **Labialized**: rounding carried onto the phoneme, the extra shaping in queen and quick.
- **Protruding**: the lips pushed forward.
- **Opened**: the mouth held a little wider.
- **Palatalized**: brightened toward the front of the mouth.
- **Velarized**: pulled back and darker, the heavier l at the end of full.
- **Aspirated**: the mouth held open a moment on the release, the breath after the p in pin.
- **Tense**: a harder, tighter version of a phoneme, common in Korean.

A cue carrying several is split into equal pieces, one for each. An empty stretch carries none, which is normal for most of a clip. Hover a bar for the full label.");

            Def(list, "0M-ipu", "Pauses",
@"How the clip breaks into runs of speech with pauses between them. A run is a stretch of continuous talking, and a pause is a gap long enough to separate one run from the next, the kind taken for a breath or at the end of a thought.

## Reading it

Each teal band is one run of speech, and the lighter regions between are the pauses, labelled with their length in milliseconds. When pitch was baked, a yellow triangle at a run's end points the way the voice was heading, and one at the start of the next run shows how far it jumped across the pause. A short amber bar at a run's end shows how drawn out its last syllable is, and a small coloured square flags a creaky, breathy or whispered ending, the least certain reading of the set. With the Cue Baker's Measure Voicing on, a run that carried sound but no voice reads faded. Hover a band or a pause for its details.

The ends of these runs are where the character shapes a question and where its head settles.

Needs a clip baked with phoneme and timing data. Without it, the row shows a placeholder.");

            Def(list, "0Q-question", "Sentence Type",
@"Whether each phrase sounds like a question or a statement, and which kind. A yes-or-no question lifts at the end and invites an answer. A statement settles. A wh-question, one that asks what, who or where, falls like a statement, but it is marked as its own kind because the face can answer it differently.

## What it does

The character answers a question the way people do. As a yes-or-no question ends, the chin lifts, the head tilts a little and the brows rise. A wh-question leans the other way, the chin dipping slightly, with a faint knit of the brow. How far the pose goes follows how sure the read is, so a guess taken from the melody alone stays gentle while a question word or a question mark reads firmly. Questions are read the way the clip's language and dialect mark them, or a tagged passage's where one covers the question, and the pose is tuned on the Prosody driver.

## Reading it

Each phrase is a faint band tinted by its kind. At its end a block reaches up for a question or down for a statement, taller the surer the call. A small cap flags the wh-furrow. Hover a band for the kind, the lean, the confidence, what the read was based on and, in a language with dialects, the dialect it was read in.");

            Def(list, "0R-trp", "Turn-Taking",
@"At each pause, how strongly the moment reads as a hand-over point, the kind of opening where one speaker finishes and another could come in. It brings the separate boundary readings together into one score.

A real silence is the surest sign, and the longer it runs the surer the read. The voice can vouch for a boundary on its own, with a pitch that falls away, a last syllable drawn out or an ending that goes creaky, but without a silence it never reaches certain. The end of a clip has no pause after it, so it is read from the voice. If your clips always end on a finished sentence, the Cue Baker's Treat Clip End As a Boundary makes every ending a firm one.

## Reading it

At each boundary a bar rises, taller the surer the read, and split so you can see what carried it: the lower part is the silence, the upper part the voice. A pink cap marks the clip's final boundary. Hover a boundary for the score and what spoke up.

For review. Nothing in the performance reads this row.");

            Def(list, "0S-breath", "Breath",
@"Where a breath could land between phrases, and how big each break is. People breathe at the openings between phrases, and the bigger the opening, the deeper and more likely the breath. So this marks each opening and sizes it, from a light comma up to a full paragraph, with a gentle nudge deeper ahead of a long run of speech. It also listens inside each pause for the soft rush of a real inhale, so the breaths the speaker actually took are marked.

## Reading it

At each opening a bar rises, taller for a bigger break, and its colour says the level. A small notch above it lifts for a deeper breath ahead of a long run and dips for a shallower one. A warm tick sits over the openings that were breathed out loud, larger the fuller the breath. Hover a break for its details.

## What reads it

The size of each break sets how far the head settles as a phrase ends, so a comma barely dips and a paragraph settles to still. Breathing that takes its breaths from these marks is planned. Until then, the character's breathing keeps its own rhythm.");

            Def(list, "0B-classes", "Phoneme Classes",
@"The family each phoneme belongs to, by how it is made: where the mouth narrows or closes, and whether the air flows freely or is stopped. Different families can still look the same on the mouth. Warm colours are vowels and cool colours consonants, and hovering a bar names its family.

- **Open central vowel**: the wide-open ah in father.
- **Rounded vowel**: the lips pushed round, the oo in boot.
- **Front vowel**: a wide, spread mouth, the ee in see.
- **Schwa**: the soft, neutral uh in about.
- **Bilabial**: the lips come together, p, b and m.
- **Dental and alveolar**: the tongue at or just behind the teeth, t, d, n, s and l.
- **Fricatives and approximants**: air through a narrow gap, f and s, or the smooth r.
- **Postalveolar and palatal**: the tongue toward the roof of the mouth, sh and y.
- **Velar and glottal**: at the back of the mouth or in the throat, k, g and h.");

            Def(list, "0C-visemes", "Visemes",
@"The cues. Each block is one mouth shape, held for as long as the block is wide, labelled with the shape's name and drawn in its colour, so a repeated phoneme is the same colour every time it comes round.

## A score, not the motion

A block says when a phoneme happens, not how long the face spends on it. Each shape's effect reaches into the phonemes around it, so blocks sit side by side while the movement they make overlaps almost all the time. Gaps are ordinary, since a pause has no cue.

## The marks on a cue

- **Stripes along the top and bottom edges** are secondary articulation, the mouth taking on qualities of the phonemes around it. The bottom stripe has a row of its own.
- **A cross-hatch behind the label** marks a weak, neutral vowel in a syllable nobody leans on, which relaxes instead of reaching its full shape.

They are the difference between speech and recitation, so a cue that looks under-shaped is usually deliberate. Hover a cue for everything the bake knows about it, and hold Shift to keep it up.

## Editing

Click a cue to scrub to its start, double-click it to change its shape, and drag an edge to retime it. Hold Ctrl (Cmd on a Mac) to drag a whole cue. See Editing Cues in the documentation.");

            Def(list, "0D-intensity", "Raw Baked Intensity",
@"How loud each phoneme was measured to be when the clip was baked, from 0 to 1. The taller the bar, the louder it was.

This is the loudness straight from the audio, before anything shapes it. Bar Coloring in the row's Settings menu shows the bars plain, or coloured by family to match Phoneme Classes.");

            Def(list, "0E-stress", "Lexical Stress Level",
@"Which syllables of each word carry stress, the push you give certain syllables as you speak. Primary stress, the strongest push in a word, draws tallest. Secondary stress, a lighter one, draws shorter. Everything else is unstressed.

Stress sits on vowels, so consonants read as unstressed. Some languages mark only whether a syllable is stressed, others mark the lighter secondary stress too.");

            Def(list, "0F-pitch", "Pitch",
@"How high or low the voice goes across the clip, traced as a yellow line. Only voiced phonemes carry pitch, so whispered ones and the gaps between words sit flat.

Start The Scale At Zero shows the whole range down to silence instead of zooming in, and Join Across Silences carries the line across the gaps rather than breaking it.");

            Def(list, "0G-loudness", "Baked Amplitude",
@"The raw strength of the voice signal, rising and falling with the rhythm of the speech and strongest on the open vowels. It is measured ahead of time and stored with the clip, where Perceived Loudness further down shapes it into how loud the voice feels to the ear.

The blue line is the strength as measured, and it is what the mouth follows when the Speech driver's source is Baked Measured Amplitude. The orange line is a smoothed version, the broad rise and fall the head and brows follow. Each is scaled on its own to fill the row.");

            Def(list, "4H-accents", "Accents",
@"The moments the voice leans on a word. With Pitch Accents they are the jumps in pitch, and with Energy Accents the swells in loudness, whichever the Prosody driver's Emphasis Source is set to. The taller the bar, the bigger the lean.

Height Measured Against sets the scale. This Clip lets the tallest accent fill the row, and Fixed 0-1 keeps the scale steady so clips can be compared side by side.");



            Def(list, "0K-pitch", "Pitch Deviation",
@"How much each phoneme's pitch stands out from the rest of the clip. Above the midline is higher than the clip's average and below is lower. One right on the average reads as zero, a real value rather than a gap.

Vowels and resonant consonants, the m, n and l kind, are each measured against their own kind and drawn in different shades. Phonemes with no voice stay blank.");

            Def(list, "0K-loud", "Loudness Deviation",
@"How much each phoneme's loudness stands out from the rest of the clip. Above the midline is louder than the clip's average and below is softer. One right on the average reads as zero, a real value rather than a gap.

Vowels and resonant consonants, the m, n and l kind, are each measured against their own kind and drawn in different shades. Silent stretches stay blank.");

            Def(list, "0K-hf", "HF Deviation",
@"How much sharper or hissier each noisy consonant is than the rest of the clip, the s, sh, t and k kind. Above the midline is hissier than average and below is duller.

Only the noisy consonants carry it, and only when there is enough sound to measure. Everything else stays blank.");

            Def(list, "0K-hfclass", "HF Deviation (Per Class)",
@"The same hiss reading as HF Deviation, measured against how that particular phoneme usually sounds rather than against the rest of the clip. An s is always hissier than an f, so this shows which s was sharper than an s usually is. Above the midline is hissier than its usual.

Only clips baked with these readings carry the row.");

            Def(list, "0K-gate", "Emphasis Stress Key",
@"The phonemes that carry the line's weight: the vowels that stand out, and a crisp consonant right beside one, so the run-up to a strong one stays clean.

Where the language marks which syllables are stressed, those are the keys. Where it does not, the keys are the phonemes that stand out most in pitch and loudness, as the rows above show. Each key is a filled block, and the gaps are the phonemes that are not keys.");

            Def(list, "0K-dur", "Vowel Duration",
@"How short or long each vowel is against the clip's other vowels. Below the midline is shorter than average. A short vowel in a syllable nobody leans on is the mark of a reduced vowel, one that relaxes toward a neutral uh instead of reaching its full shape.

One of the readings behind the cross-hatch on the Visemes row, shown with Centralization and the Reduction Key. Only clips that carry these readings show the group.");

            Def(list, "0K-cent", "Centralization",
@"How far each vowel sits from the clip's average vowel, the neutral middle a relaxed vowel drifts toward.

It is a noisy reading, so it only ever deepens a reduction the other readings found, and never decides one on its own.");

            Def(list, "0K-reduce", "Reduction Key",
@"Which vowels are reduced: the weak ones in a syllable nobody leans on, which relax toward a neutral uh instead of reaching their full shape. The Visemes row shows the same reading as the cross-hatch behind a cue, in one colour for a reduced vowel and another for one that was released.

A solid bar is a vowel the audio confirms is reduced. A faded one could have been, but was released because it was stressed or held long enough to be heard in full. The taller the bar, the surer the call. It is worked out live from the current settings, so a change shows here straight away.");

            Def(list, "0P-cpp", "Breathiness",
@"How clear or breathy each voiced phoneme is. A firm voice comes out as a strong, clear tone, and letting more air through buries that tone in a wash of air. Taller is clearer and shorter is breathier, with a guide line at the clip's average. Phonemes too short to measure, or with no voice, stay blank.

For review, measured when voice quality is baked. Nothing in the performance reads it.");

            Def(list, "0P-hnr", "Voicing Clarity",
@"How clean each voiced phoneme is, clear voice against noise. A settled voice is mostly clean tone, where a rough, hoarse or strained one carries more noise. Taller is cleaner, with a guide line at the clip's average.

For review, alongside Breathiness. Measured when voice quality is baked, and nothing in the performance reads it.");

            Def(list, "0P-loud", "Perceived Loudness",
@"How loud the voice is moment to moment, weighted the way the ear hears it, where Baked Amplitude is the raw signal. The label in the corner gives two readings for the whole clip, jitter and shimmer, the tiny wobble in pitch and in loudness. Both are low for a smooth voice and higher for a rough or shaky one.

For review, measured when voice quality is baked. Nothing in the performance reads it.");



            Def(list, "1A-anticipation", "Anticipatory Offset",
@"How far ahead of each phoneme the mouth starts moving, so a shape begins to form a moment before you hear it. In real speech the mouth runs slightly ahead of the voice, and without that lead a character looks like it is reacting to the audio rather than saying it.

Lines link each phoneme's heard time on the left to its earlier start on the right. Set by Use Anticipatory Offset and Offset (ms), under Timing.");

            Def(list, "1C-boundaries", "Effective Boundaries",
@"The full stretch of time each phoneme shapes the mouth, which runs wider than the phoneme itself. The mouth moves into a shape before it is heard and lets go after it has passed.

Three lanes per phoneme: head is the lead-in, body the phoneme itself, and tail the release. Where one release overlaps the next lead-in, their lanes bite into each other. How far a phoneme reaches depends on its kind. A closing one needs only a moment, while a rounded one sets up much earlier.

Set by Extensions, Head Extension and Tail Extension.");

            Def(list, "1D-envelopes", "Raw Cue Envelopes",
@"How each phoneme's shape fades in, holds and fades out over its own stretch of time, before any of them overlap. It is how present one shape is at each moment, on its own. How the overlaps are shared is the Strategy row below.

Each kind of phoneme has its own rise and fall. A hard stop snaps on, and an open vowel eases in.

Envelope sets it:
- **Curves**: shaped rises and falls, with the peak free to sit earlier or later in the phoneme.
- **Ramps**: straight rises and falls.
- **Disabled**: no envelope, and the row stays empty.");

            Def(list, "1S-strategy", "Strategy",
@"How overlapping phonemes share the mouth when more than one is active at once. They do not land one after another. They overlap and bleed into each other, and this decides how much of each shows, which is what keeps the mouth flowing instead of snapping from pose to pose.

Two settings in the Coarticulation section decide it:
- **Coarticulation**: each phoneme blends into its neighbours, and nearer ones pull harder. Some hold their shape firmly, a closing one keeps its closure, while others give way easily. It follows a widely used model for coarticulation.
- **Envelope**: each phoneme's share follows its own fade, as the row above shows.

With Coarticulation Inactive and Envelope Disabled nothing blends. The first phoneme active holds the mouth outright, and changes land as hard cuts.

The row's title names which it is showing. Coarticulation draws the pull of each phoneme, with a dimmer line for that pull shaped by its fade when Envelope is on. Envelope draws each phoneme's share. Stepped draws one bar for the phoneme holding the mouth.");

            Def(list, "1-out-weights", "Final Activation Weights",
@"Each phoneme's final share of the mouth, once the overlaps are settled. The pulls from the Strategy row are balanced into shares of the whole mouth, so a moment reads as mostly one shape with a little of its neighbours.

Where phonemes hand off, the shares crossfade, one easing out as the next eases in, which is what keeps the mouth flowing. Under Stepped there is no crossfade, and each one holds the whole mouth until the next takes over.");



            Def(list, "2-unfiltered-loudness", "Unfiltered Loudness Per Cue",
@"The raw loudness of each phoneme, straight from its source, before anything shapes it. Where it comes from, the bake or the live audio, follows the source chosen on the Speech driver. A live source arrives already held up by the Live Amplitude Floor.");

            Def(list, "2B-curves", "Vowel/Consonant Power Curves",
@"How strongly each phoneme drives the mouth after a curve that lifts or lowers vowels and consonants separately, so quiet vowels open the mouth more, or loud consonants are reined in, each without touching the other. At no change the row passes the loudness straight through.

Set by Vowel Intensity Curve and Consonant Intensity Curve.");

            Def(list, "2C-classbase", "Loudness Per Cue",
@"How strongly each phoneme drives the mouth after the curves and after any minimum its kind holds, which keeps a naturally open phoneme reading more open than a closed one, even on a poor recording. Without one, the Gain Floors alone set the lowest point.");

            Def(list, "2D-floors", "Gain Floors",
@"A floor under each phoneme's strength, so nothing gets so quiet its shape disappears. Vowels usually get a higher floor so the mouth always opens visibly, and consonants a lower one. With both at zero the row does nothing.

It lifts how emphasised a phoneme reads as well as how loud, and it only sets a lowest point, so each one still eases in and out. Turn on Show Only This Step's Effect in the row's settings to see the floor itself rather than the result.

Set by Vowel Floor and Consonant Floor.");

            Def(list, "2E-loudnesssignal", "Loudness Signal",
@"One smooth loudness curve for the whole clip, the steady sense of how loud the speech is moment to moment. Unlike the rows above it is a single flowing line, gliding toward the Loudness Per Cue values rather than jumping between them.");

            Def(list, "2E-prominencesignal", "Prominence Signal",
@"One smooth curve for how much each moment stands out from the line. Where the Loudness Signal follows how loud the voice is, this follows how much a moment is stressed, gliding toward each phoneme's reading the same way.");

            Def(list, "2E-combined", "Combined Gain Per Cue",
@"The final strength driving each phoneme's shape: loudness and prominence blended in the balance set on the Speech driver, then lifted or trimmed by stress and variation, and never below the floor. This single strength is what opens the mouth.");

            Def(list, "2F-stress", "Stress Modulation",
@"Eases off the unstressed vowels so the stressed ones stand out. That is the rhythm of speech: the syllables you lean on move the mouth more than the weak ones between them. Stressed vowels and consonants are left alone.

With Show Only This Step's Effect on, in the row's settings, the row shows what this step does on its own, unstressed vowels dipping below the line and the rest staying on it. Turn it off for the running strength.

Set by Use Stress Modulation and Unstressed Scale.");

            Def(list, "2F2-key", "Speech Stress Key",
@"How stressed each syllable reads, from the recording as well as from the dictionary. Plenty of languages do not mark stress in their words, so listening to the delivery gives every language a rhythm.

It weighs how high the pitch runs on a syllable, how long the syllable is held, and what the dictionary says where it says anything. The reading is taken on the syllable's vowel and stands for the whole syllable, so its consonants lean in with it.

Above the line is a syllable that stands out, below one that is eased off. With Show Only This Step's Effect on, the row shows the reading itself. Off, it shows which phonemes the scaling reached.");

            Def(list, "2G-perturb", "Organic Variation: Perturbation",
@"A tiny random wobble on each phoneme's strength, so the same one never comes out exactly the same twice. Without it every ah opens the mouth by precisely the same amount, which reads as mechanical.

With Show Only This Step's Effect on, in the row's settings, the row shows the wobble alone. Turn it off for the running strength.

Set by Use Organic Variation, Use Intensity Perturbation, Intensity Perturbation and Perturbation Speed.");

            Def(list, "2H-effort", "Effort",
@"Scales the whole mouth up or down by how much effort the speech carries, so a louder, more forceful delivery drives bigger movement. It follows the live audio's energy as a line plays, so in this preview, with no live audio, it holds steady and the row stays flat.

With Show Only This Step's Effect on, in the row's settings, the row shows the effort amount alone. Turn it off for the running strength.");

            Def(list, "2I-jitter", "Jitter",
@"A last small wobble shared across the whole mouth, where Perturbation roughens each phoneme on its own. The running view also folds in the overall intensity you set, so it is the full picture rather than the wobble alone.

With Show Only This Step's Effect on, in the row's settings, the row shows the wobble alone. Turn it off for the running strength.");



            Def(list, "3A-constriction", "Constriction Enforcement",
@"Presses the mouth into the contact a phoneme needs, closed or against the teeth. Those phonemes do not read as themselves unless the contact really forms, and a loud vowel beside one can hold the mouth open through the blend, so this presses it home whenever one of them leads. When it shares the moment with others, the press eases in proportion.

The highlight marks where it acts, and the curve shows how hard the mouth is pressed.

Set by Use Constriction Enforcement, Min Level and Enforcement Strength.");

            Def(list, "3B-shimmer", "Organic Variation: Blendshape Shimmer",
@"A faint, constant shimmer across the mouth shapes, a living motion so the face never holds perfectly still. The row draws the wave for one shape, so you can read its size and speed.

Set by Use Shimmer, Shimmer Amount and Shimmer Speed.");

            Def(list, "3C-jawmicro", "Organic Variation: Openness Micro-Movement",
@"A tiny, constant drift in how open the mouth is, so it never sits perfectly still while holding a phoneme. A slow sway and a quicker flutter blend into a small, natural wander, drawn here directly.

Set by Micro-Movement Amount, under Organic Variation.");



            Def(list, "4B-threshold", "Pitch / Threshold",
@"The smoothed pitch of the voice drawn against the level the brows answer to, showing the band where they lift and where they lower.

It applies under the Prosody driver's Signal drive mode, with Brow Drive Mode on Absolute Threshold and the brows reading pitch. In any other setting the row stays empty.");

            Def(list, "4E-energy", "Energy / Threshold",
@"The smoothed loudness of the voice drawn against the level the brows answer to, showing where they lift and where they relax.

It applies under the Prosody driver's Signal drive mode, with Brow Drive Mode on Absolute Threshold and the brows reading loudness. In any other setting the row stays empty.");

            Def(list, "4F-emphasis", "Emphasis",
@"The accent strength on each stressed syllable, the one value the brows and the head both take their beat from. The taller the mark, the more that syllable stands out, measured against the rest of its own line.

It applies under the Prosody driver's Emphasis drive mode. Under Signal or None the row stays empty.");

            Def(list, "4A-brow", "Brow Signal",
@"The brow movement that rides the voice, lifting on the moments being leant on and settling between them. Drawn around a centre line, with the brows raised above it.

Under the Emphasis drive mode the brows lift on each emphasised syllable, together with the nod. Under Signal, Brow Drive Mode decides when they rise:
- **Peak**: on the moments that stand out, settling between them.
- **Absolute Threshold**: whenever the voice climbs above a level set for the character, for a steadier lift.

Brow under Enable switches it off, and the row stays empty.");

            Def(list, "4C-headpitch", "Head Pitch",
@"The head nodding with the voice, dipping into the moments that carry weight and coming back out. Under the Emphasis drive mode it nods on each emphasised syllable, and under Signal it follows the voice's loudness. Drawn around a centre line, with the head nodding down above it.

Head Dip under Enable switches it off, and the Head Dip section sets how far it goes.");

            Def(list, "4D-headyaw", "Head Yaw",
@"A slow side-to-side drift of the head at the pauses between phrases, each time toward a fresh direction, so the movement never falls into a pattern. It runs the same way in both drive modes.

Set by Head Turn under Enable, and by Horizontal Range (deg), Smoothing (Hz) and Settle Threshold in the Head Turn section.");

            Def(list, "4G-headroll", "Head Roll",
@"The small sideways tilt of the head as a question ends, the look of someone waiting on an answer. It is the third way the head moves, after the nod and the drift.

It plays on a baked line under the Emphasis drive mode, with Question Head Tilt & Lift on, wherever the bake found a question.");



            Def(list, "5A-final", "Final Output Per Viseme",
@"How much of each mouth shape lands on the face, drawn as stacked bands from nothing up to full. It is the end of the chain and the row to read for what the audience will see, all but the last small touches added to each shape.

It is worked out by playing the clip, so it needs a sweep behind it. Auto keeps one current, which is why the row is usually just there.

Compare it with the Visemes row when something looks wrong. A shape in the cues but flat here means the cue is fine and something further down is holding it back. A shape missing from both means the bake.");



            Full(list, "phonemecuebaker.audio", "Audio",
@"The recording the cues are baked from.

Mode takes one clip or a folder of them. Single Clip accepts an asset dragged in from the Project window or a path to a file on disk, whichever you have, and Batch takes a folder and finds each clip's transcript for itself.

You do not need audio to start. A typed transcript with no recording is a valid state, and the bake button offers to synthesize the speech first.

See The Cue Baker in the documentation for the batch workflow.");

            Full(list, "phonemecuebaker.pipeline", "Recognizer",
@"How your audio is read, and what does the reading. This is where a bake is configured, and everything below it is about where the files go.

## Strategy

Three routes, and the picker offers only the ones your language can take.

- **Accurate** runs the recognizer built for your language against your transcript, with that language's own refinements. It is the best result FaceCue produces, and it needs one of the tuned languages.
- **Multilingual (Rough)** runs the multilingual model on its own, without those refinements. It shares the same foundation, so it is a real step above reading the audio blind, and it reaches far more languages.
- **Universal (Crude)** reads mouth shapes straight from the audio, with no transcript, no language and nothing to download. It takes anything, and it is crude. It appears only where the OVRLipSync plugin is installed.

## Language and Recognizer

Language is the language spoken in the recording, and it has to match the audio. It is not a preference, it picks the model that will be listening.

For a language spoken in more than one dialect, the picker beside Language chooses which, so pick the one your speaker speaks, and the bake records it. Spanish is said a little differently from region to region, in a few of its sounds and, in the Caribbean, in how a yes-or-no question ends. The performance follows the Spanish dialect you pick.

Recognizer picks how that language is read, and the options are of two kinds. A transcript decoder is given the words and only has to work out when each one was said, which is why it is the more accurate of the two and the one to reach for whenever you have the script. A free decoder works out the words as well as the timing, so it is less exact, and in exchange it needs nothing from you at all.

On the Multilingual route these become one Mode control carrying the same pair, and its Language field reads the transcript to work the language out for itself.

Setup, beside the recognizer, is where a missing model is downloaded. The bake stays unavailable until it arrives, and the window says which one is missing.

## Backend

Which part of your computer does the work. CPU runs everywhere, and DirectML and CUDA hand it to your graphics card, with the dots showing what this machine supports. It changes how long a bake takes and nothing else.

## When should you touch this?

Set Strategy, Language and Recognizer to match the project, and the dialect beside Language to match your speaker. Leave Backend on whichever option is fast and healthy on your machine.

See Recognizers in the documentation for which route covers your language.");

            Full(list, "phonemecuebaker.transcript", "Transcript",
@"The words spoken in the recording. A transcript decoder reads them alongside the audio and lines the two up, which is what makes a bake accurate, and tags written into the same text tell the character how to feel while it speaks.

## Where the words come from

- **Plain Text** keeps what you type here with the bake.
- **TXT Sidecar** is a text file, usually sitting beside the audio.
- **CSV Index** is one spreadsheet holding the lines for many clips, matched by clip name.

The last two re-read from their source, so a change on disk shows up here rather than being quietly overridden by something typed earlier. With no transcript at all, Generate Transcript writes one from the audio, which is usually better than baking without one.

## Tags

A tag wraps the words it applies to. The tag itself is never read as part of the line, so it cannot disturb the lip sync.

```
This is a <Proud>great place to live</Proud>!
Then, <Thinking>what was it called</Thinking>, the blue one.
She said <Korean>반갑습니다</Korean> and left.
He waved, <Spanish dialect=Spain>hasta luego</Spanish>.
The <SayAs as=year>2010</SayAs> model.
```

There are four families:

- **Emotion** puts an emotion on the character for those words. The baker accepts any name and stores it as written, and each character's emotion rig map decides how it looks on that face. FaceCue ships a fixed set of emotions, so a name outside it bakes cleanly and then has nothing to play.
- **Cognitive** marks a moment the character's attention goes inward. Thinking, Agitation and Excitement, each with a short form.
- **Language** marks a stretch spoken in another language, written the way you would say the name in English. For a language spoken in more than one dialect, the tag can name the dialect as well, spelled as the Cue Baker's dialect pickers show it. A tag that names a dialect can also mark a stretch of the clip's own language.
- **Say As** says how to read a number, where the reading matters and the digits alone cannot settle it.

Names are matched whatever their case, and the cognitive and language names are reserved, so everything else is read as an emotion.

## Shaping an emotion tag

Four attributes, each with a single-letter short form, since a densely tagged script gets unreadable fast. Anything you leave out is inherited from the character.

```
<Proud intensity=0.6 rampUp=0.3 rampDown=0.8>I built this myself</Proud>
<Sad i=0.8 u=0.1 d=0.8>Darkness.</Sad>
```

intensity (i) is how strongly the emotion plays, from 0 to 1. rampUp (u) and rampDown (d) are how long it takes to come in and to fade, in seconds. rampSemantics (rs) is where those ramps sit relative to the words, which is Plateau against Envelope, set per tag or once for the project under Emotion Handling.

A typo costs you the tag, not the bake. A misspelled emotion name is still a valid emotion tag, just one your character has no entry for, and a tag you never close is closed for you at the end of the clip.

See Transcript Tags in the documentation for the families in full, and for how tags overlap and nest.");

            Full(list, "phonemecuebaker.output", "Output",
@"Where the cue file is written. Leave the path empty and it lands beside the audio it was baked from, which is what you want most of the time, so an empty field here means that rather than unconfigured.

In a batch that empty field does more than it looks like. Each cue file goes beside its own audio, so a batch drawn from several folders writes back into each of them. Set a folder to gather everything in one place instead.

## Overwrite Policy

A cue file can be edited by hand in the Cue Clip Composer, which makes a re-bake destructive, so the baker asks what to do about clips that already have one.

- **Skip** bakes only the clips with no cue file yet, and leaves the rest exactly as they are.
- **Overwrite** bakes everything again, replacing what is there.
- **Ask** prompts when it finds existing output, then does what you chose.

Before anything is replaced, the cue files already there are copied into a backup folder beside them, one folder per run, so nothing is lost silently.");

            Full(list, "phonemecuebaker.bake", "Bake",
@"One button, and it reads what you have given it.

With audio and a transcript it bakes. With audio and no transcript it offers to write one first. With a typed transcript and no audio it offers to synthesize the speech. Whichever it is, the button says so before you press it.

If it is unavailable, the line above it says what is missing.");

            Full(list, "phonemecuebaker.results", "Results",
@"What the bake produced, and where to send it.

Show In takes you to the file. The Cue Clip Composer is the one worth building a habit around, since it plays the result back and lets you correct it.

Add To registers the output so a character can find the clip by name when it plays.

This is the step that is easy to miss. Baking writes the cue file, it does not tell the character the file exists, and a clip that was baked but never added plays with a still mouth. The Console says so when it happens, naming the clip it could not find.");

            Full(list, "phonemecuebaker.audio_preprocessing", "Audio Pre-Processing",
@"Before anything listens to the recording, the baker cleans it up and puts it in a standard shape. The clearer the signal the recognizer is handed, the better the mouth movement that comes out of it.

The high-pass filter takes out low-frequency rumble, the kind of sound that is more felt than heard: air conditioning, a hand on the microphone, traffic through a wall. Cutoff sets where the filtering starts and Order sets how sharply it cuts. Most recordings need no change.

Sample Rate and Channels describe the format the rest of the bake is built around, so they are locked.

Worth knowing: each phoneme's loudness is measured from this same cleaned-up audio, and that loudness is what opens the mouth wider on a strong sound than a weak one. So heavy-handed cleaning here reaches the performance, not only the recognition.

## When should you touch this?

Raise the cutoff if your recordings carry obvious low-end noise. Otherwise leave this section alone.");

            Full(list, "phonemecuebaker.analysis_compression", "Analysis Compression",
@"Compression evens out the gap between the loud and the quiet parts of a recording, so quiet speech still registers clearly instead of being lost beside a louder word. It is applied to the copy of the audio the baker analyses, never to your file.

The controls are the standard ones. Ratio is how firmly the loud parts are reined in, Threshold is the level where it starts acting, and Attack and Release are how quickly it clamps down and lets go.

Worth knowing: each phoneme's loudness is measured from this same analysed audio and drives how far the mouth opens. Strong compression flattens the natural loud and soft variation, which makes the mouth movement more uniform. Light compression keeps speech readable without flattening it.

## When should you touch this?

Leave it on and untouched for most recordings. Lower the ratio, or turn compression off, if you want the mouth to track the original dynamics more closely.");

            Full(list, "phonemecuebaker.cue_merging", "Same Viseme Policy",
@"When the baker works through your audio it finds each phoneme as it was actually spoken, its phone sound, and times it into a cue: an instruction to put the mouth in one shape, from here to here. A word is a short run of them, and a phoneme whose mouth clearly moves twice is split into two.

The recognizer often produces several cues in a row asking for the very same shape, with tiny silent gaps between them. This section decides what happens to those repeats.

- **Policy** decides how a pair of same-shape cues within the gap is treated. Extend Fill keeps both and closes the silence between them, Merge fuses them into one longer cue, and None leaves them exactly as they are.
- **Gap** is the longest silence still counted as part of the same run. A bigger gap reaches across more and gives fewer, longer cues. A smaller one keeps more detail and allows more flicker.
- **Min Cue Duration** would drop any cue shorter than the value you set. Leave it at zero, since the character copes with very short cues on its own and dropping them here only throws detail away.

Two things this deliberately does not do. It never touches two different mouth shapes, only repeats of the same one. And it leaves a diphthong split on purpose, a vowel that glides between two shapes inside one phoneme, like the middle of say, because the character needs both halves to animate the slide.

Worth knowing: the character eases its way from one shape into the next anyway, so even untouched repeats usually come out smooth on the face. This stage tidies the data rather than rescuing anything, which is why it rarely needs to be exactly right.

## When should you touch this?

Almost never. If the mouth flickers between identical shapes, raise the Gap a little or switch the Policy to Merge. If quick speech looks mushy, lower it.");

            Full(list, "phonemecuebaker.speech_edge", "Speech-Edge Normalization",
@"Before the cues are made, the baker works out where speech actually begins and ends in the file, ignoring the silence either side. That stretch is the speech window.

Recognizers are not always tidy at the edges. One starts the first mouth movement during the silent lead-in, another leaves the last cue hanging into the silence after the voice stops. This section lines the cues up with the window, so the mouth starts moving when the voice does and settles when it stops.

The toggle turns the whole behaviour on and off. It matters most on a project that mixes recognizers, because it makes them all agree about where the mouth starts and stops moving.

The other controls feed the speech detector that defines the window: how loud a moment must be to count as speech, and how long to wait before deciding speech has ended.

## When should you touch this?

Keep it on. You would turn it off to diagnose a timing problem. If the mouth starts moving slightly before or after the voice, the detector's controls are where to look.");

            Full(list, "phonemecuebaker.confidence", "Confidence",
@"A recognizer reports how sure it was of each phoneme it labelled, and this section drops the ones it was least sure of.

The case it is built for is a phantom word: a recognizer inventing a phoneme or two in the silence before anyone has started speaking. Nothing was said, so the mouth should not move, and those invented cues are the least certain in the clip.

- **Region** sets how far the filter looks. Leading Only is the careful choice, reaching only into the silence before speech begins, and All checks the whole clip.
- **Threshold** is how sure the recognizer must be for a cue to survive.
- **Aggregation** is how a phoneme's certainty is read, and it is there for comparing readings rather than for tuning.

One safeguard worth knowing: if the rule would drop every cue it backs off and keeps them all, on the reading that the recognizer had a bad run rather than that every word was invented. Cues from recognizers that report no certainty are always kept.

## When should you touch this?

Turn the filter on if you see stray mouth movement during silent lead-ins. Otherwise leave it alone.");

            Full(list, "phonemecuebaker.mid_silence", "Mid-Utterance Silence Truncation",
@"Sometimes a single phoneme is given a long cue while the speaker was not making that sound for all of it. They paused for breath, closed their mouth before the next phoneme, or let a vowel trail into silence. If the cue holds the mouth in shape across that silence, the face looks like it is holding a phoneme you cannot hear.

This trims a cue back to where the phoneme actually stops. It only ever shortens one, never stretches it.

## Combination Mode

Silence is judged two ways at once, one listening for the voice and one watching the level, and the two do not always agree. This is where you say what happens when they differ.

AND waits for both, which is the cautious reading and leaves a cue longer. OR takes whichever comes first, which acts more often and cuts closer.

The rest is sensitivity: how long a silence has to last to count, and how quiet counts as quiet. They are set to catch a real breath or a closed mouth without nibbling at ordinary speech.

## When should you touch this?

Leave it on and untouched for most content. Reach for OR or the dials only if you can see the mouth holding shapes through pauses, or the reverse, phonemes cut short.");

            Full(list, "phonemecuebaker.intensity", "Intensity",
@"Intensity is how loud each phoneme is, measured from the audio and baked into every cue. It is what opens the mouth wider on a strong vowel than on a mumbled one, so the face matches the energy of the speech.

This section chooses how that loudness is read. Source Method is the main control, and the one it arrives on follows how much speech a phoneme carries rather than raw volume, so a loud breath does not open the mouth the way a loud vowel does. The others are alternatives for comparing readings.

What is measured here is only the starting point. When the character speaks, its own settings reshape this value before it reaches the face, and it can ignore the baked value entirely and follow the live audio instead. So this decides the raw material and the character decides what to do with it.

## Class Floors

A safety net for visibility. A phoneme can be measured so quiet that its shape would barely appear, even where you would want to see it. A floor sets a minimum for a family of phonemes, so anything quieter is lifted to it, and zero means no minimum. Raising one guarantees that family always opens the mouth at least a little.

## Normalization

Raw loudness comes out on a scale that depends on the recording. Normalization rescales every clip onto the same range, so a quiet recording and a loud one both use the full range of mouth movement instead of one looking permanently sleepy.

- **Class Mode** takes the clip as a whole under Uniform. Per Class weighs vowels and consonants apart, which tends to hurt lip sync, since it can make consonants read as strongly as vowels.
- **Method** decides what counts as the loudest the clip gets. The one it arrives on looks past a single freak peak, so one shouted word does not flatten everything around it.
- **The window controls** let that reading follow the clip rather than being fixed for all of it, for a recording whose level drifts as it goes.

## When should you touch this?

Leave Source Method on Spectral Composite unless you are comparing measurement styles, and leave Class Mode on Uniform. Raise a family's floor only if that kind of phoneme consistently looks too flat on the face.");

            Full(list, "phonemecuebaker.loudnorm", "Audio Normalization (Loudnorm)",
@"Recordings arrive at wildly different volumes. This brings every clip to one standard loudness before analysis, so a project behaves consistently from file to file instead of one clip being analysed loud and the next one quiet.

The main control is the integrated loudness target, in LUFS, the broadcast unit for it. True-Peak Ceiling and Loudness Range are the safety and dynamics controls, and the mode and limiter shape are advanced choices for how the levelling is applied, where the gentlest is the one to want, since it keeps the audio friendly for the recognizer.

This is levelling for the whole clip, which makes it the counterpart of Analysis Compression rather than the same thing. Loudnorm sets the overall level, compression shapes the variation inside it.

## When should you touch this?

Almost nothing here needs changing. Change the loudness target only if you have a standard to hit, and leave the advanced options alone unless the loudness terms are familiar.");

            Full(list, "phonemecuebaker.decode_tuning", "Recognizer Decode Tuning",
@"How a recognizer's raw, moment-to-moment reading becomes cues and pauses. What you see here depends on the recognizer you picked.

## Retain Gaps

Every recognizer leaves short silences between phonemes, and this decides which of them survive as real pauses.

- **Never**: every gap is filled, each phoneme stretching up to the next, and no pause survives.
- **Always**: every gap is kept.
- **Above Threshold**: a gap is kept only when it is longer than the threshold, about the length of a short breath, so breaths and pauses survive while the tiny gaps inside connected speech are smoothed over.

A few free recognizers hold this on Above Threshold, because they read noticeably worse without it.

## Trim Gaps To Silence

A long, held sound can look to a recognizer like a gap, the same as a real pause. With this on, a gap keeps only the part where the voice has actually stopped: the mouth stays with a held sound and rests once the audio falls silent. It applies under Above Threshold.

## Free Decode Refinements

A recognizer with no script has to work out the words as well as their timing, and its reading is rougher for it. These rows are experimental ways to tidy that up, and testing showed they rarely help and often hurt. They appear only for a free recognizer.

## When should you touch this?

Leave Retain Gaps and Trim Gaps To Silence as they arrive unless you are chasing a specific pause or breath problem, and leave the refinements alone.");

            Full(list, "phonemecuebaker.cross_language", "Cross-Language Detection",
@"Some lines change language partway through. Read as a single language, the mouth barely moves over the part in the other one, because only one language was ever picked for the whole clip. This pass listens to the audio for the change, reads each part with the language it is in, and can mark what it found in the transcript so the bake does the same.

## What it can and cannot find

It needs a real stretch of the other language to hear, a clause or a sentence rather than a word. A single word is out of reach: there is too little sound in one to name a language from, and chasing them costs more than it gives. A word or two of another language is usually better handled as its own clip.

## Aggressiveness

One control, from careful on the left to eager on the right. Every step on it was measured over hundreds of lines, and the rows underneath show what that step is choosing for you. Moving right finds briefer changes of language and marks more of them on lines that never changed at all. The two figures above the rows are the whole trade: how often it finds a change that is really there, and how often it invents one that is not.

## Custom

The same rows, yours to set. Nothing about a combination you pick has been measured, so treat it as something to try on your own lines rather than something with numbers behind it. Worth knowing before you start: a shorter listening length does not buy finer detection, it only makes the reading wrong more often in both directions, missing real changes and inventing ones that never happened.

## Write Tags

With this on, the transcript comes back carrying the same language tags you would have written by hand, so the bake reads each part with the right voice and you can check and correct what was found. With it off the pass still reads each part correctly, but nothing records where the language changed. The tags it writes name a language and never a dialect, so where the language has more than one, the passage takes the dialect chosen for it under Dialect Tag Handling in the Cue Baker's settings.

## When should you touch this?

Leave it off for a project whose lines each stay in one language, since it adds a pass over the audio and has nothing to find there. Turn it on when you have lines that switch, and start on the step it arrives at. Move it up only if you can see it missing changes you know are in the audio, and read over the tags it writes when you do, because the eager steps can also name the wrong language on a part that really did change.");

            Full(list, "phonemecuebaker.language_tuning", "Language Tuning",
@"Small fixes that only make sense for one language, so the section shows only the ones for the language you have selected. If it is empty for yours, there is nothing language-specific to adjust.

Each fix corrects something the general pipeline gets wrong for that language's speech. In casual Brazilian Portuguese, for instance, people often drop the r at the end of a word, saying falá rather than falar, while the pronunciation dictionary still expects it, so the recognizer puts an r on what is actually silence. A fix for that case removes the phantom cue. Each one describes what it does when you hover it.

Some suit one kind of recording and not another. That Portuguese fix belongs on casual, conversational speech. On formal or scripted lines, where the final r is usually pronounced, it would strip a real phoneme.

## When should you touch this?

Only when a fix's description matches a problem you are actually hearing.");

            Full(list, "phonemecuebaker.emotion_handling", "Emotion Handling",
@"An emotion tag wraps a stretch of the script, and there are two reasonable readings of what those words mean. Both produce visibly different performances from the same tag in the same place, so this is where you say which one the baker assumes for a tag that does not say for itself.

## Plateau

The tagged words are the emotion at full. It has arrived by the first tagged word and only starts letting go after the last, so the rising and the falling sit outside them. Reach for it when the tag marks the part of the line that is the emotion.

## Envelope

The tagged words hold the whole shape. The emotion reaches full a little after the first tagged word and has started fading before the last, so nothing spills outside what you wrapped. Reach for it when the tag marks a stretch the emotion moves across.

## What Envelope leaves alone

It only insets a side whose length the tag writes itself. A rampUp or rampDown left out comes from the character, and its real length is not known until the line plays, so that side stays as Plateau reads it. A tag asking for envelope with neither one written bakes the same under both readings, and the baker says so rather than leaving you wondering.

Any single tag can override this for itself with rampSemantics, so the project setting answers for the tags that stay silent rather than being a rule they all follow. Changing it re-times nothing already baked.

## When should you touch this?

Use Plateau if you mostly tag where an emotion peaks, and are happy for it to reach a little either side of the words. Use Envelope if you write ramp lengths often and want a tag to mean exactly the stretch you wrapped.");

            Full(list, "phonemecuebaker.non_speech_sounds", "Non-Speech Handling",
@"Not every sound in a line is a word. Written into the transcript, the ones that are not are played as what they are, a laugh on the mouth and the face, a hum held, any other sound with the mouth at rest, rather than said as words or lost in the gaps between them.

## Laughs

A laugh has no words in it, so speech models hear it as little more than silence, and the words either side of it can drift into the gap. Marking where a laugh sits keeps it in its own stretch of the line, plays it on the mouth as laughter, and leaves the words around it where they were said.

## Writing a laugh

```
<Laugh>haha</Laugh> You did not.
Oh, <Chuckle>hehe</Chuckle> sure.
That's the plan? <Laugh/> No.
Well, <Laugh linger=2 emotion=Contemptuous>heh</Laugh> that went well.
```

Wrap a laugh in a laugh tag, written however you want it to read, and the whole of it plays as one laugh rather than being said. A chuckle is the smaller laugh, and the two tags shorten to Lgh and Chu. A bare tag marks a laugh without writing one out. A laugh plays where it is heard in the line, and stops where the line goes quiet. A tag reads the same in every language, which makes it the clearest way to mark a laugh. For words said through a laugh, use an emotion tag such as Amused instead.

A laugh tag can also shape the emotion it plays, as the last line shows. linger, from 1 to 6, is how long it stays on the face afterwards. emotion picks a different emotion for this one laugh, or none for no emotion at all, and it holds even with Laugh Emotion turned off.

## Laugh Detection

Tags reads only the laugh tags. Tags & Transcript also reads the laughs written out as words, haha, jajaja, 哈哈 and the other spellings each language uses, and plays them as laughter rather than saying them. A single ha stays a word, since it is as often a reply as a laugh.

## Laugh Emotion

A laugh is more than the mouth. The emotion played over it lets the rest of the face take part, a little softer over a chuckle than over a full laugh, and it stays on the face for a while after the laugh ends, longer after a longer laugh. Pick the emotion and how strongly it shows, choose how long it lingers with Laugh Linger, or turn it off to keep the laugh on the mouth alone.

## Hums

A hum like mhm or mmm is a held sound, not a word. Marked as a hum, it holds for as long as it lasts, with the lips shut for a closed hum, instead of being read as its letters.

```
<Hum>mm-hm</Hum> I'll be there.
Right. <Hum/> Go on.
```

Wrap a hum in a hum tag and it plays as the hum it spells. A bare tag marks a closed hum without writing one out.

## Hum Detection

Tags reads only the hum tags. Tags & Transcript also reads the hums written as words, mhm, М-м-м, shhh and the backchannels each language uses, such as mm-hm or угу. A hum that opens the mouth, like uh-huh, stays a word.

## Sounds

A sigh, a cough or a breath is no word at all. A sound tag keeps its stretch of the line and lets the mouth rest through it, so the words around it keep their places. Whatever it wraps is never said.

```
<Sound/> Fine. I'll go.
I told you, <Sound>coughs</Sound> I'm fine.
```

## Stage Directions

[…] Square Brackets, (…) Round Brackets and *…* Asterisks decide what happens to directions written that way, such as [laughs] or (sighs). Read as Words reads them like the rest of the line. Remove takes them out. Sound Tag reads a laugh direction as a laugh and anything else as a sound. A synthesised voice never says a direction under Remove or Sound Tag.

## When should you touch this?

Use Tags if your transcripts write laugh sounds you want said as words. A laugh keeps the rhythm it was recorded with, and Fallback Laugh Pace sets the beat only for one too soft to make out. Lower it for a slow, rolling laugh, and raise it for a giggle.

Laugh Linger sets how long a laugh stays on the face. The low settings suit a short, dry or sardonic laugh that is gone as soon as it is over. The middle settings fit most laughs. The high settings suit a warm, happy laugh whose good mood carries on through the rest of the line. Set it per laugh with linger on the tag when one laugh needs to read differently from the rest, and give that laugh its own emotion when the usual one is wrong for it.

Leave the bracket settings on Read as Words unless your scripts carry stage directions. Use Sound Tag where a direction is a sound, and Remove where it describes a manner or a listener, such as [whispering], since that has no sound of its own.");

            Full(list, "phonemecuebaker.number_handling", "Number Handling",
@"A recognizer hears words. It does not hear 1987, so a transcript with digits in it does not line up against audio of someone speaking. This step spells each number out before the alignment runs, and the number then gets the same mouth shapes as any other word.

## Markers

Where a number carries a sign in the text itself, it is read accordingly.

```
3.14        three point one four
$5.50       five dollars and fifty cents
5th         fifth
5-10        five to ten
007         zero zero seven
```

With Markers off, only bare whole numbers are read, always as plain counts.

## Year Heuristic

A bare four-digit number has nothing in it to say whether it is a year or a count. With this on, one inside the year range is read as a year, and with it off it is read as a count. Dialogue carries plenty of four-digit quantities that are not years, so weigh that before turning it on.

English and German are the two languages that read a year differently from an ordinary number. Everywhere else a year is spelled the way the number is, which is what a speaker of those languages would do anyway.

## Say As

Wrap a number in a tag to force a reading whatever the toggles say.

```
The <SayAs as=year>2010</SayAs> model cost <SayAs as=currency code=USD>$40</SayAs>.
```

The reading can be year, cardinal, ordinal, currency, decimal, range or digits. A hyphenated pair reads as a range, or digit by digit for a phone number or a code.

## When should you touch this?

Leave Markers on. Turn the Year Heuristic on for year-heavy, historical or narrative writing, and leave it off where four-digit counts are common. Reach for a Say As tag for the occasional number the automatic reading gets wrong.

See Transcript Tags in the documentation for the readings in full.");

            Full(list, "phonemecuebaker.tag_dialects", "Dialect Tag Handling",
@"Some languages are spoken differently from region to region, so a passage tagged in one of them is given a particular dialect. This is where you choose which, for the passages whose tag does not say. Each language with dialects has a row, and a language with only one shows it fixed.

It reaches only passages in a language other than the clip's. In a Spanish clip, a Spanish tag that names no dialect takes the one picked beside Language in the Recognizer section.

## Naming one in the tag

A tag that names its dialect wins over this setting.

```
He waved, <Spanish dialect=Spain>hasta luego</Spanish>.
```

## When should you touch this?

Pick the dialect your characters mostly speak in these passages, so you do not have to name it in every tag. For Spanish, the mouth follows it when Handling, under Language Spans in the Recognizer section, is on Per Language, which reads each passage again in its own language. Caribbean also changes how the passage's yes-or-no questions are read. A project whose lines stay in one language can leave it alone.");

            Full(list, "phonemecuebaker.prominence", "Prominence",
@"How much each word is leant on, measured from the recording and baked with the cues. The character reads it to lean into the words that carry weight, in the mouth and in the small movements of the brow and head, so a line is delivered rather than recited.

The rows underneath decide how a word earns that reading. They are set from the research and rarely want moving.

## When should you touch this?

Leave it on. Turning it off costs the character its sense of emphasis.");

            Full(list, "phonemecuebaker.viseme_mapping", "Viseme Mapping",
@"Now and then a recognizer reports a phoneme its language has no mouth shape for, and the mouth simply does not move there.

Approximate Viseme Fallback lets a near shape stand in rather than skipping it.

- **Auto** allows it for the broad multilingual recognizers, which are meant to be forgiving, and keeps the per-language ones strict, where a missing phoneme is worth seeing as a real gap.
- **Force On** applies it to every recognizer.
- **Force Off** keeps them all strict.

## When should you touch this?

Force it on if a language you bake often leaves visible holes in the mouth movement.");

            Full(list, "phonemecuebaker.syllabification", "Syllabification",
@"Groups the phonemes into syllables and marks the vowel at the heart of each one. The character reads that shape for emphasis, for where a breath belongs, and for the stretch on a last word before a pause.

The rows underneath cover the languages whose syllables do not divide the way English's do.

## When should you touch this?

Leave it on. Without it the character loses the beat of the line and reads flatter for it.");

            Full(list, "phonemecuebaker.pauses", "Pauses",
@"Where the speaking stops and starts again. The clip is split into runs of speech with pauses between them, and each pause is measured, which is what lets the character breathe where the speaker did and hand the conversation over at the end of a thought.

Each boundary also carries where the voice was heading. That is what separates a finished thought from one still going, and a question from a statement.

The rows underneath decide how a pause is found and how a boundary is read. They are set from the research.

## When should you touch this?

Leave it on. Turn it off only to leave the pause data out of a bake.");

            Full(list, "phonemecuebaker.voice_quality", "Voice Quality",
@"The texture of the voice, measured alongside the phonemes: how breathy or how clear it is, how steady, and how it trails off at the end of a phrase.

The character can read that as feeling, so the same words spoken softly and pushed hard do not wear the same face.

## When should you touch this?

Leave it on.");

            Full(list, "phonemecuebaker.turn_taking", "Turn-Taking",
@"How strongly each boundary reads as a place to hand the conversation over. A long pause with the voice settling is an invitation for someone else to speak, and a short one with the pitch still up is not.

The character times its blinks, glances and breaths against that reading, which is what makes a pause look like the end of a turn rather than a gap.

## When should you touch this?

Leave it on.");

            Full(list, "phonemecuebaker.breath", "Breath",
@"Marks the boundaries where a breath belongs, and how deep it reads.

Speech rides on the exhale, so a character that never breathes reads as artificial, and one that breathes in the wrong place reads worse. This is where the right places are found.

## When should you touch this?

Leave it on.");






            Full(list, "speechtools.synth.input", "Input Text",
@"The words to speak.

- **Plain Text** is a line you type into the window.
- **TXT** is one text file, spoken as written.
- **CSV** is one row of a spreadsheet, chosen by its clip id.

Batch takes a folder of text files, skipping the ones that already have audio, or a CSV index with one row per clip. The CSV is the better of the two for real work: a whole scene lives in one file, its per-row language column means a multilingual scene needs no separate passes, and it is the same shape the transcript tools read and write.

## Language

Pick one, or let Auto read it from the text. It decides how the letters are pronounced, so it matters more than it looks, and the same spelling is said differently from one language to the next.

A stretch marked as another language is spoken in that language, using the same tags the baker reads, so a line marked up once carries through both. Give such a stretch a sentence to work with rather than a word, and the Console says so when it sees one too short to place.

Speech generation reaches fewer languages than recognition does. Check yours in the documentation under Language Support.

A line too long to speak in one go is split at natural breaks in the text and joined back together, so you can paste a paragraph in and get one clip out.");

            Full(list, "speechtools.voice", "Voice",
@"Whichever voice is selected on the Registered Voices tab, either the one that comes with the speech pack or one you built yourself.

That tab is where you switch voices, rather than a picker inside each tool, so the choice holds across this window's own tools. The Cue Baker keeps its own selection, and reads the same folder of voices.");

            Full(list, "speechtools.pipeline", "Pipeline",
@"The model doing the work, and the hardware it runs on.

Nothing here ships with the package. Each tool downloads what it needs the first time you use it and then runs on your machine, and a tool whose model is missing says so rather than failing partway.

The hardware is the one the Cue Baker uses, so a machine set up for its graphics card bakes and generates on it alike.");

            Full(list, "speechtools.synth.output", "Output",
@"Where the clip is written, and what it is called.

Output Beside Source writes it next to the text file it came from. Turn it off and everything goes to the output folder instead.

The name matters more than it looks, because **the name is what pairs a clip with its cues later**. Left alone it comes from the text, the file name or the clip id, so a batch named from its clip ids drops straight into a bake and a registry with nothing to rename.

When a name is already taken, Skip keeps what is there and saves the new take beside it under a free name, Overwrite replaces it, and Ask asks each time. Skip is the safe one for a batch you are re-running.");

            Full(list, "speechtools.results", "Results",
@"The button that runs the job, and where what it produced went.

Show In takes you to the result, in the Project window or on disk. A generated clip is an ordinary recording as far as the rest of FaceCue is concerned, so it bakes and plays like anything else.");

            Full(list, "speechtools.recognize.input", "Input",
@"The recording to transcribe. Single takes one clip, either an asset from your project or a path to a file on disk.

Batch takes a folder and skips the clips that already have a transcript, so running it again after adding recordings only does the new ones.");

            Full(list, "speechtools.recognize.pipeline", "Pipeline",
@"Which language the clip is in, and which model listens to it.

Pick the language, or pick Auto to have it detected. Auto is reliable on a clean recording of one language, and naming it yourself is worth doing when you know it, since a short clip gives the detector little to go on and a wrong guess produces a transcript that looks plausible and is not.

Strategy chooses the model. Multilingual reaches every supported language. Specialized is English only and about twice as fast, and it produces the same English transcripts, so an English project transcribing a lot is worth the swap. Name English on the multilingual model and the window offers it.

Recognition reaches a wider set of languages than baking does. Check yours in the documentation under Language Support.");

            Full(list, "speechtools.recognize.output", "Output",
@"Where each transcript goes, and what it is written as.

Format picks the shape: a text file per clip, or one index listing many of them, which is the shape the other tools read and write.

Output Beside Source writes each transcript next to the recording it came from, which is where the baker looks for one without being told. Turn it off and everything goes to the output path instead.

A clip whose transcript was turned down is left without one. A transcript decoder has nothing to line such a clip up against, so bake that one with a free decoder instead.");

            Full(list, "speechtools.convert.source", "Source",
@"The performance to move onto another voice.

Everything about how the line was said carries across: the timing, the stress, the pauses, the rise and fall. What changes is who it sounds like. So a flat read converts into a flat read in a different voice, and a delivery that is wrong stays wrong.

Single takes one clip, an asset from your project or a path to a file on disk. Batch takes a folder and skips the clips that already have a converted version, so a re-run only does what is new. Each converted clip is named after its source, which keeps a batch traceable.

Any language works, and a clip is handled up to about 80 seconds at a time.");

            Full(list, "speechtools.convert.output", "Output",
@"Where the converted clip is written, named after its source with the suffix added. The same overwrite choices apply as elsewhere in the window: keep what is there, replace it, or be asked.

Bake the converted clip rather than the original. The two have the same timing, so reusing the original's bake looks like a shortcut, but cues describe the audio they were made from, and the converted take is the one that ends up in your game.");

            Full(list, "speechtools.restoration", "Speech Restoration (Experimental)",
@"Experimental: cleans up each line as it is saved. A generated or converted voice can carry a faint hiss around the words, and this clears it while keeping the words and their timing as they were.

It can also change how the voice sounds, so that a voice you know well may not sound like itself. How much depends on the voice and on the delivery.

It is one setting, shared by the Synthesize and Convert tabs here and by the Cue Baker, so turning it on in one place turns it on for all of them.

## When should you touch this?

When the hiss around a voice bothers you more than a change in its sound would. Listen to a few lines with it on and off before you keep it.

Speech Restoration is its own download. Turning it on shows a button to get it from the Setup window, and lines are saved without it until then.");

            Full(list, "speechtools.createvoice.restoration", "Speech Restoration (Experimental)",
@"Experimental: cleans up the recording before the voice is made from it, so the voice takes on the speaker rather than the hiss or the room in the recording.

It sits after Denoise and does a different job. Denoise takes out the background noise, and this cleans up the voice itself, so a recording can use either, both or neither.

It can also change the character of the voice that comes out of it.

## When should you touch this?

For a recording with hiss or a room sound you don't want in the voice. Build the voice both ways and compare before you keep it.");

            Full(list, "speechtools.createvoice.reference", "Voice Reference",
@"The recordings the voice is built from. A reference is an audio clip from your project or a path to a file on disk, and you can give it more than one.

What makes a good reference is what you would expect: clean speech, one speaker, no music underneath, and a decent stretch of ordinary talking rather than a single word. What is being captured is the character of a voice, so a reference that is all shouting produces a voice that only knows how to shout.

A few seconds of clean speech works best for a single reference. More than one clip is worth it when no single recording covers the range you want, and how they are joined is its own choice: butted together, blended across the join, or read as one continuous take. Blending is the safe one when the clips were recorded at different times, since a hard join can leave a click that the voice then learns from.

How several clips are pooled into one voice is a separate control again, and the honest way to use it is to build the voice both ways and compare.

**You need the rights to the voice you are cloning.** Building a voice from a recording of a real person is a decision about that person, not only about your project. Use recordings you own or have permission to use, and treat a cloned voice the way you would treat any other likeness.");

            Full(list, "speechtools.createvoice.output", "Output",
@"Where the voice is written, named after the reference clip unless you name it yourself.

That folder is the one the Registered Voices tab lists, and it is shared with the Cue Baker's own voice picker, so a voice built here can be chosen anywhere a voice is needed with nothing else to do.

A voice is a file. There is no account and nothing that expires, so a voice kept inside the project folder travels with the project and is there for anyone who opens it.");

            Full(list, "speechtools.exaggeration", "Exaggeration",
@"How much character the delivery has.

Low is flat and even, which is what you want for a narrator, or for placeholder lines that should not distract anyone. Higher is more performed, with more movement in the pitch and more contrast between the words that are leant on and the ones that are not.

It is the one control here worth experimenting with, because it changes the read more than anything else does.");

            Full(list, "speechtools.denoise", "Denoise",
@"Cleans a noisy reference, one recorded on a poor microphone or in a live room, before the voice is captured from it, so that noise never bakes into the voice.

Worth leaving off for studio audio, where it has nothing to remove and can only take something away.

The threshold decides how hard it cleans, where higher cleans almost everything and takes some of the voice with it. Adaptive leaves an already-clean reference untouched, which is what you want across a set of mixed quality.

Denoise is a separate download, offered the first time you reach for it.");

            Full(list, "speechtools.recognize.long_clips", "Long Clips",
@"A clip too long to take in one pass is transcribed in pieces, each split where the speaker pauses so no word is cut in half.

Shortest Piece is how short a piece may be. Shorter pieces give the split more places to look for a pause, at the cost of running the model more times, and near the top of the range the split has so little room that it can miss a good pause.

## When should you touch this?

Lower it for speech that runs on with few clear pauses in it. Otherwise leave it alone.");

            Full(list, "speechtools.recognize.discard", "Discard Bad Pieces",
@"Over a stretch with nothing to transcribe, speech models tend to invent a plausible sentence rather than stay quiet. Anything invented here is spoken by your character later, so a piece that reads as wrong is thrown away rather than kept.

The switches decide which kinds go: a piece the model itself reports as silence, one where it got stuck saying the same thing over and over, and one it was simply unsure of. The values underneath set how sure it has to be for a piece to survive, and how repetitive counts as stuck.

Reject Invented Transcripts goes further and turns down the whole clip when the finished transcript reads like one of those inventions. A rejection is reported in the Console along with the text that was thrown away, so you can check the call was right.

## When should you touch this?

Leave the switches on. Lower the certainty if invented sentences are surviving over quiet stretches, and raise it if real speech is being dropped on a quiet recording.");

            Full(list, "speechtools.recognize.written_text", "Written Text",
@"English writes no space before a question mark, and keeps a contraction like ""don't"" as one word. A speech model can get both wrong, leaving a space before the mark or splitting the contraction into ""do n't"". Tidying joins them back, which reads correctly in English and wrongly elsewhere, since French and several other languages do put a space before their closing punctuation.

Auto follows the language, tidying English and leaving every other language exactly as heard. The row underneath reports what Auto resolves to for the language in hand.

The bake reads the words as they are written, so a contraction left split is read as two words, and the mouth follows. For English, tidying changes the performance as well as the text.");

            Full(list, "speechtools.synth.delivery", "Delivery",
@"How the line is read.

- **Pacing** is how quickly the voice moves through it. A long paragraph tends to drift faster on its own, and easing this down keeps it measured.
- **Exaggeration Amount** is how animated the read is, from flat and even to strongly expressive.
- **Variation** is how much one take differs from the next on the same line. Lower is steady and close to the voice, higher finds more natural phrasing and occasionally something odd.

Every voice answers to these differently, so a value that suits one can be wrong for another.

## When should you touch this?

This is the group worth reaching for. It changes the read more than anything else in the pane.");

            Full(list, "speechtools.synth.chunked", "Chunked Synthesis",
@"Whether a long line is spoken as one take or broken into several, and where the breaks fall.

A line longer than the voice can speak in one go has to be split, and the split looks for a natural break in the text rather than a fixed length, so the takes join back together without a seam in the middle of a phrase.

## When should you touch this?

Leave it. Reach for it only if a long line is coming back joined awkwardly.");

            Full(list, "speechtools.synth.guard", "Hallucination Guard",
@"A voice can run on past the end of the words, repeating a phrase or trailing into speech that was never in the text.

Repetition Control is how hard the synthesis works to stop that. Higher holds a take to the words it was given, and pushed far it can clip a line that genuinely repeats itself.

## When should you touch this?

Raise it if takes are running on. Otherwise leave it.");

            Full(list, "speechtools.synth.verify", "Content Check",
@"Listens back to each take and runs it again when the words that came out are not the words that went in.

It costs time, since a take that fails is synthesized more than once, and it catches the case a batch would otherwise carry through to a bake unnoticed.

Attempts is how many times a line is retried before the best take is kept, and Minimum Length keeps the check off lines too short to judge.

## When should you touch this?

Worth turning on for a batch you are not going to listen through yourself.");

            Full(list, "speechtools.synth.trim", "Trailing Trim",
@"Every take ends on a little quiet, and sometimes on a faint bump after the last word. This cuts that away so the clip ends where the line does.

The controls set how quiet counts as the end, how much room is left after the last word, and how much low rumble is ignored while deciding.

## When should you touch this?

Leave it on. Turn it off if a clip is losing the tail of its last word.");

            Full(list, "speechtools.synth.fade", "Lead-out Fade",
@"Softens the very end of the clip so it fades out instead of stopping sharply.

Length is how long that fade runs. A short one is enough to take the edge off a hard cut, and a long one eats into the last word.

## When should you touch this?

Leave it. Lengthen it only if a clip still ends abruptly after the trim.");

            Full(list, "speechtools.synth.silence", "Edge Silence",
@"How much quiet the clip keeps at each end, before the first word and after the last.

A little of it gives a line room to breathe where it plays, and none at all starts the clip on the first sound. It is silence added around the take rather than anything done to the speech.

## When should you touch this?

Add a beat at either end if your lines are starting or cutting off too abruptly in the game.");

            Full(list, "speechtools.voices.folder", "Folder",
@"Where the voices live. It is shared with the Cue Baker, so pointing it somewhere else moves both.

Because a voice is a file in a folder, managing them is file management: removing a voice means removing its file, and moving voices between projects means copying them. One inside the project folder travels with the project, where one kept elsewhere on your machine is a voice your teammates do not have, and that shows up as a generation that cannot find its voice.");

            Full(list, "speechtools.voices.list", "Voices",
@"The catalogue: the voices in the folder below, plus the one that comes with the speech pack.

Selected is the column that matters. It picks the voice this window's Synthesize and Convert use, so this is where you switch voices rather than hunting for a picker inside each tool. The Cue Baker keeps a selection of its own.

New voices are built on the Create Voice tab, and they appear here as soon as they are saved.");



            Full(list, "oneclickwizard.slot", "Drop Your Character In",
@"The character to set up, and the name for what the wizard creates.

## Character

A scene object, a prefab, or a model from the Project window. You can also drop it anywhere on the window. The wizard reads its meshes and bones, and the next page shows what it found.

A character without facial blendshapes has nothing for a face to move, so no family recognises it. The wizard still sets up its gaze, which is often all a background character needs.

## Name

Names the files FaceCue creates for this character. Left empty, the character's own name is used.

The first apply fixes it. Running the wizard again writes to the same files whatever the character is called by then, so a rename means undoing the setup and applying fresh.

## Preexisting Brain

Shown only when the character already carries a brain somewhere below the object you dropped. The wizard adds its pieces beside that brain, since that is where FaceCue looks for them.

Nothing is written to your project until the Apply step, so it is safe to step through just to see what the wizard finds.");

            Full(list, "oneclickwizard.detect", "Confirm The Family Is Right",
@"What the wizard recognised on this character. Everything here is a readout, and the choices are made on the next page.

## Two kinds of bar

The family bars say how sure the wizard is about the rig. Every bar below them says how much of a recipe this rig can carry. A standard export from a supported family usually comes out fully covered. A trimmed or custom export comes out partial, which means some recipes have fewer blendshapes to work with, not that anything is broken.

## Rig Families

Where the character comes from: Character Creator, Daz, MetaHuman, VRoid and so on. The closest match is chosen for you. When two score close, the wizard says so and asks you to pick on the next page. When nothing matches, the wizard sets up the character's gaze only, and you can still pick the family yourself on the next page if you know it.

## Real Speech

The mouth-shape recipes this family offers. **Composed**, the suggested one, builds each mouth shape from the rig's smaller mouth blendshapes, and reads better on most rigs. **Direct** uses the rig's own viseme blendshapes.

## Pseudo-Speech

The fallback that moves the mouth from how loud the audio is, used if a baked clip is ever missing. **Small-Medium-Large Bands** opens the mouth wider as the audio gets louder. **Pseudo-Viseme** picks from a handful of mouth shapes, so it looks a little more articulated.

## Eye Look

Shown only when the rig can aim its eyes two ways, by turning eye bones or by blending look-direction blendshapes. Auto picks bones when the rig has them.

If the top family is your character's and each group has at least one option that matches, the defaults on the later pages are the right ones.");

            Full(list, "oneclickwizard.readiness", "Select A Flavour, Or Trust Auto",
@"A flavour is a way of building the same part of the face. Pick one for each part, or leave it on Auto, and see what each part will get before anything is written.

## The flavours

Each flavour suits some rigs better than others, and the bar beside it shows how much of it this character can carry. **Composed is the suggested flavour for speech**, and **Auto** picks it whenever the rig carries enough of it. The box beside each picker shows what Auto chose.

- **Composed** (suggested) builds each mouth shape from the rig's smaller mouth blendshapes, and reads better on most rigs.
- **Direct** uses the rig's own ready-made mouth shapes, the visemes it shipped with. They are usually blended, since few rigs match FaceCue's set exactly.
- **Eye Bones** turns the eyeballs, the smooth way most rigs move their eyes.
- **Gaze Blendshapes** blends look-direction shapes instead, for rigs that carry those but have no eye bones.

Composed and Direct mean the same thing on both speech pickers.

## The pickers

Only the pickers this family has a choice for are shown.

- **Family** changes the detected family. **Blank** sets up the gaze only, with an empty Gaze & Blink map and no other.
- **Real Speech** is how the mouth forms the words, Composed or Direct.
- **Pseudo Speech** is the loudness fallback, in two kinds. **SML Bands** opens the mouth wider as the audio gets louder. **Pseudo-Viseme** picks between a handful of mouth shapes, so it looks a little more like speech. Each comes as Composed or Direct. Left on Auto it follows Real Speech, so both use the same blendshapes. Once you set it, it stays set, and Auto hands it back.
- **Eye Look** is Eye Bones or Gaze Blendshapes, on rigs that offer both.

## Match Assessment

One row per part of the face.

- **Full**: everything the recipes asked for was found on the rig.
- **Partial**: some of it was found. The map is written with what matched.
- **Unsupported**: nothing was found, so no map is written unless you ask for one on the next page.

Click a row to see what was skipped and why. Some rows also list recipes to **fill in later**. This family does not provide them, so they are created empty for you to shape yourself.

## When should you touch this?

Partial is usually fine. A rig missing a few mouth blendshapes comes out Partial on speech and still talks well. Unsupported on a part you need is the one to act on, and it usually means the wrong family was picked.");

            Full(list, "oneclickwizard.apply", "Apply, Or Adjust First",
@"What the wizard adds and writes, and the button that runs it. Every default is the usual choice, and every row has its own explainer.

## What is on this page

- **Wizard Actions**: the switches for wiring the brain, running the blendshape census, wiring the eyes, and giving them this family's settings.
- **Mandatory Components**: the four pieces every character needs. They arrive with the first driver.
- **Channel Drivers & Maps**: one row per driver on the left and one per map on the right, each with a picker that decides what Apply does with it. The lines show which driver uses which maps.
- **Output folder**: where the maps are written.
- **Sources & Bridges**: the audio the character speaks through, the optional children that tell it about its surroundings, and the bridges to other tools.

## Running it

- **Apply in Scene** sets up a scene object where it is.
- **Create Scene Instance** places a copy of a prefab or model in the open scene and sets that up. The asset itself is untouched.
- **Apply to Prefab** edits the prefab itself, so every instance of it gets the setup.

The whole apply is one undo step in the Editor, except Apply to Prefab, which saves into the asset. Either way, the last page has an undo that removes what the wizard added.");

            Full(list, "oneclickwizard.verify", "Verify",
@"What still needs you, what the wizard did, where it put it, and the way back.

## Needs Attention

What the character still needs that the wizard can't settle for you, such as a head or eye bone it couldn't choose between, a rig that isn't humanoid for parts that read one, or blendshapes that need measuring again. Each has a **Resolve** that fixes it, or opens what does. The box turns red while something stops part of the character working, and amber while something is only worth a look. It shows only while something needs you.

## Created Rig Maps

Every rig map this Apply made or wrote again, and how well each one matched: Full, Partial, or Blank when nothing on the rig matched it and the map is there for you to fill in. A map you kept, or one an earlier setup made, isn't listed. Open a row's details to see what was skipped, or which recipes were left empty for you to fill in. **Tune It** opens the map in the Face Rig Designer to reshape it, and **Show In** finds the file in the Project window or on disk. Folded, it names each map beside how it matched. It opens by itself after an Apply that made a map.

## Blendshape Census

Which of the character's blendshapes actually move, and how many of each the maps use. Folded, it shows that measure as a bar, and **Show Options** adds **Re-run Census** and, under it, the **Per Renderer** and **Per Driver** breakdown as the brain shows it. Re-run Census measures again and changes nothing else. It opens by itself while the census needs measuring again, which is listed under Needs Attention.

## What Got Applied

Everything Apply changed, told under the Apply step box that chose it: Wizard Actions, Mandatory Components, Channel Drivers & Maps, and Sources & Bridges. **Added** is what it put on the character and **Created** the maps it made. **Changed**, **Rewritten** and **Reset** are what was already there and got the wizard's version. What it left as it was isn't listed: a map you kept, or a part set to None on the Select step. Folded, it counts each kind of change along one line, and **Show Options** lists every change on a line of its own. Undo Applied takes back what is Added, and the maps it Created.

## Undo Applied

**Undo Setup** takes back what the last Apply added, and nothing the character already had. It removes the components and sources that Apply added, and the scene copy if it made one, and deletes the maps it created. A map you reapplied OneClick to stays, since that file was there before, and so does a map you made by hand or another character's. Settings Apply changed on what the character already had, such as a Full Reset or the eye settings, are not put back.

It is offered only while there is something to take back, and is gone once Unity reloads its scripts. The wizard then returns to Apply with your choices still loaded.");



            Full(list, "oneclickwizard.drivers", "Channel Drivers",
@"One row per driver, with a picker beside it that decides what Apply does with that driver. A driver is the component that plays one part of the performance: the mouth, the emotions, the eyes, the brows and head, the breathing.

## A driver the character does not have yet

- **None** leaves it out.
- **Create** adds it to the character, along with the mandatory components every driver needs.

Prosody and Breath need the Speech Driver. Setting either to Create sets a missing Speech Driver to Create too, with its Real Viseme map, and a link on it says why. Setting Speech back to None takes them with it.

When no family recognises the character, only the Eyes Driver starts on Create.

## A driver the character already has

The row carries a check in a circle.

- **Keep** leaves it as it is.
- **Full Reset** returns it to its defaults, including anything you assigned to it, and sets it up again.

## Set All

**Set All**, on the title, gives the drivers the same choice at once, and offers only the choices that would reach one. None and Create are there while the character is missing a driver, and reach every driver it does not have yet. Keep and Full Reset are there while it has one, and reach every driver it has. Each one can still be changed afterwards.");

            Full(list, "oneclickwizard.maps", "Channel Maps",
@"One row per map, with a picker beside it that decides what Apply does with that map. A map is the file that tells FaceCue which of this character's blendshapes to move for each mouth position, expression and blink.

## A map the character does not have yet

- **None** leaves it out.
- **Create** writes it and assigns it to its driver.

A part the Select page read as Unsupported, and every map on Blank, starts on None, since there is nothing to put in it. Create makes an empty one to fill by hand. The Gaze & Blink map is the exception: it starts on Create, empty if need be, so the eyes always have a map to shape.

## A map the character already has

The row carries a check in a circle, and hovering its name shows the file.

- **Keep** leaves it as it is. This is the choice for a map you have tuned by hand.
- **Create** writes a new map and assigns it instead. The one it replaces stays in the project, unassigned.
- **Reapply OneClick** rewrites the assigned map from this family, so every character that uses it changes with it, and anything tuned in it is lost.

## Set All

**Set All**, on the title, gives the maps the same choice at once, and offers only the choices that would reach one. None and Create are there while the character is missing a map, and reach every map it does not have yet. Keep, Create and Reapply OneClick are there while it has one, and reach every map it has. Each one can still be changed afterwards.");

            Full(list, "oneclickwizard.channel.viseme", "Real Viseme Map",
@"The mouth shapes for speech, one recipe for each mouth position speech uses, built from this rig's blendshapes. This is the map lip sync plays, and the one most worth keeping.

Its recipes follow the Real Speech flavour on the Select page, Composed or Direct. Every one of them can be inspected and reshaped in the Face Rig Designer afterwards.");


            Full(list, "oneclickwizard.channel.amplitude", "SML Map",
@"The mouth's fallback, driven by how loud the audio is rather than by the words. If a baked clip is ever missing, the face can fall back to it and keep talking instead of going still.

Its name follows the Pseudo Speech pick. **SML** (small, medium, large) opens the mouth wider as the audio gets louder. **Pseudo Viseme** uses the same loudness to pick between a handful of mouth shapes.

Neither is meant to match real speech. It is worth having anyway, since it is the safety net.");

            Full(list, "oneclickwizard.channel.expression", "Layered Emotion Map",
@"The expressions emotions are built from: a smile, a frown, raised brows, narrowed eyes. Each emotion mixes several of them, each with its own weight and timing, so it arrives as a face doing several things slightly out of step rather than one pose fading up.

This is the map the Emotion driver plays on **Layered Emotions**, on top of the talking.");

            Full(list, "oneclickwizard.map.solid", "Solid Emotion Map",
@"A second way to show emotion: one whole-face recipe per emotion, rather than emotions mixed from smaller expressions. It is simpler to shape by hand, and suits a rig built around whole emotion blendshapes.

It is the one map the wizard leaves out unless you ask for it. It is built from this family's expressions, the same ones the Layered map starts from, and handed to the Emotion driver beside the Layered map, so switching between the two later is a setting on the driver rather than a rebuild. The character keeps using Layered until you switch.");

            Full(list, "oneclickwizard.channel.eyes", "Gaze & Blink Map",
@"The blendshapes that go with the eyes: the blinks, the pupils, the lids and brows that follow a look, and the look itself on a rig that aims its eyes with blendshapes.

The eye settings, bones or blendshapes and how far the eyes turn, come from **Configure Gaze Calibration**, and the eye bones from **Configure Gaze Chain**. Writing this map changes neither.");

            Full(list, "oneclickwizard.channel.prosody", "Prosody Brow Map",
@"The brow shapes the voice moves: the lift on the words it leans on, the settle between them, and the gather on a question.

You never place these. The Prosody driver works out when they play from the line as it goes. The head moves with the voice too, but that turns bones and needs no map.");




            Full(list, "oneclickwizard.action.controller", "Configure Brain",
@"Points the brain at the character and finds its head bone.

A character root you set on the brain by hand is kept rather than replaced, so running the wizard again does not undo your own wiring. Clear it on the brain first if you want the wizard to work it out again.");

            Full(list, "oneclickwizard.action.bones", "Configure Gaze Chain",
@"Finds the eye bones and sets how far the neck and body follow a look, from this family's skeleton, or from the rig itself when no family recognises the character. It is what carries a glance through the body instead of stopping it at the eyes.

It is the same setup as **Auto-Setup** on the Eyes driver, so it can be run again from there later.");

            Full(list, "oneclickwizard.action.eyecalibration", "Configure Gaze Calibration",
@"Gives the eyes this family's settings: whether they turn by bones or by blendshapes, and how far they go.

It keeps the eyes turning the way their Gaze & Blink map expects. On a character that is already set up, it updates the eye settings without rebuilding the map. Turn it off to keep eye settings you have tuned by hand. When Wizard Actions is folded, Apply asks before it replaces eye settings the character already has.

Anything the family does not set goes back to its default, so settings left behind by a different family do not linger.");

            Full(list, "oneclickwizard.action.census", "Blendshape Census",
@"Measures which of the character's blendshapes actually move anything, and records it on the brain. It creates nothing and changes no setting.

Exported characters often carry every blendshape on every mesh, so a mouth blendshape exists on the boots as well as the face and moves nothing there. The census finds those so the character never spends time driving them.

An out-of-date census cannot break a character, since anything it has not measured is still driven. After you change the rig, run it again from the brain.");



            Full(list, "oneclickwizard.driver.speech", "Speech Driver",
@"Forms the mouth from speech, from the cues in a bake or from the audio as it plays. It plays the Real Viseme map and the loudness fallback, and Prosody and Breath both need it. Almost every character wants it.

Already on the character, the row carries a check in a circle and offers **Keep**, or **Full Reset**, which returns it to its defaults, including anything you assigned to it, and sets it up again.");

            Full(list, "oneclickwizard.driver.emotion", "Emotion Driver",
@"Plays emotions on top of the talking, from the Layered map and from the Solid map if you make one.

Emotion is always authored. It comes from cues you bake or place, or from your own code, and is never guessed from the voice.

Already on the character, the row carries a check in a circle and offers **Keep**, or **Full Reset**, which returns it to its defaults, including anything you assigned to it, and sets it up again.");

            Full(list, "oneclickwizard.driver.eyes", "Eyes Driver",
@"Where the character looks, and everything that keeps a resting face alive: the blinks, the lids, the pupils, the small movements of the eyes, and the head sway underneath. It plays the Gaze & Blink map, and Configure Gaze Chain wires it to the eye bones.

Already on the character, the row carries a check in a circle and offers **Keep**, or **Full Reset**, which returns it to its defaults, including anything you assigned to it, and sets it up again.");

            Full(list, "oneclickwizard.driver.prosody", "Prosody Driver",
@"Moves the brows and head with the voice: a lift on the words being leant on, a nod into the moments that carry weight, and a slow drift that settles in the pauses. None of it is placed by hand. It follows the line as it plays.

It needs the Speech Driver, so setting it to Create sets a missing Speech Driver to Create too. Already on the character, the row offers **Keep** or **Full Reset**.");

            Full(list, "oneclickwizard.driver.breath", "Breath Driver",
@"A breathing cycle that runs all the time, shaped by speech and by effort. On most characters it moves the chest and shoulders. A character that is not breathing reads as a prop, even when nobody watching can say why.

It needs the Speech Driver, so setting it to Create sets a missing Speech Driver to Create too. It has no map to write. Already on the character, the row offers **Keep** or **Full Reset**.");



            Full(list, "oneclickwizard.mandatory.facecuebrain", "Brain",
@"The piece every driver runs through. It holds what the whole character shares: which meshes carry the face, which bone is the head, and what your game has told it about the world.

It arrives with the first driver and cannot be left out, so its picker only shows whether it is coming. Already on the character, it offers **Keep**, or **Full Reset** to return it to its defaults.");

            Full(list, "oneclickwizard.mandatory.speakercontext", "Speaking",
@"Follows what the character is saying: which clip is playing, how far through it is, and how loud it is at this moment. It is what keeps the mouth and the voice together.

The **Audio** row under Sources & Bridges gives it the audio source to follow. It arrives with the first driver and cannot be left out.");

            Full(list, "oneclickwizard.mandatory.listenercontext", "Listening",
@"The other half of Speaking. Where Speaking follows the character's audio, Listening follows where it stands in the conversation, such as being spoken to or waiting for an answer, so the face can react while no sound is playing.

Every character carries it, even one that is never spoken to, and it sits idle until something drives it. It arrives with the first driver and cannot be left out.");

            Full(list, "oneclickwizard.mandatory.facecueresolver", "Face Output",
@"Brings every driver together into the one face the character wears. When two drivers want the same blendshape at once, speech opening the mouth while an emotion holds a frown, it decides how much of each shows.

It arrives with the first driver and cannot be left out. Most characters never need its settings touched.");



            Full(list, "oneclickwizard.source.audio", "Audio",
@"The audio source the character speaks through. The wizard adds it as a child and hands it to Speaking, which follows it to keep the mouth on the voice. Almost every character wants this one.

If the character already has one, the row carries a check in a circle and keeps it rather than adding a second.");

            Full(list, "oneclickwizard.source.look", "Look Target",
@"Tells the eyes what to look at. The wizard adds it as a child and hands it to the brain. Without one, the character looks wherever it was last told to.

The picker lists every component in your project that can do the job: the shipped example, and any source of your own, written to connect FaceCue to your game, as soon as it compiles. Your pick is remembered for the next character.");

            Full(list, "oneclickwizard.source.dialogue", "Dialogue State",
@"Tells the character whether it is being spoken to, and whether it owes an answer. A character can tell it is talking from its own audio, but it cannot tell it is listening, so without this it never looks like it is.

A dialogue system usually needs only a few lines to answer these two questions. The picker lists every component that can, the shipped example and your own alike, and remembers your pick.");

            Full(list, "oneclickwizard.source.strain", "Strain",
@"Tells the character how hard it is working, on two separate axes: how hard it is breathing, and how much its eyes are straining. The first deepens and quickens its breathing, the second brings on a squint.

It only matters once your game has a notion of effort to report. The picker lists every component that can, the shipped example and your own alike.");

            Full(list, "oneclickwizard.source.light", "Light",
@"Tells the pupils how bright the scene is, so they widen in the dark and narrow in the light. Without it they still respond to what the character feels and thinks, but a character walking from daylight into a cave keeps daylight pupils.

The shipped examples include one you set by hand and two that measure the scene around the character, and a source of your own appears beside them.");

            Full(list, "oneclickwizard.action.ccbridge", "Character Creator Bridge",
@"Keeps this Character Creator character's own scripts in step with FaceCue. On a CC5 HD character, Reallusion's Bone Driver moves the brows, the eyes and the corrective shapes from the face's own shapes. The bridge makes those follow the face FaceCue draws, while FaceCue keeps the eyes and the head. The Bone Driver as saved is left untouched.

On the Standard and Traditional tiers, which have no pupil blendshape, it also sizes the pupils through the eye's material, so pupil dilation still reaches the character.

It goes on the model root. It is offered only to characters that need it, and adds nothing if the bridge is already there.");

            Full(list, "oneclickwizard.action.vrmbridge", "VRM Bridge",
@"Stops this character's VRM scripts from overwriting the face FaceCue drives. Without it, VRM can reset the mouth's vowels and the blinks every frame, or make them flicker on a distant character. With it, the hair and clothes still move, and swing with the head FaceCue turns.

While it runs, VRM's constraints and its own animation playback pause. A character that needs them can keep VRM's whole update with **VRM's Own Update**, run before FaceCue. The VRM Instance as saved is left untouched.

It goes beside the VRM Instance. It is offered only to VRoid characters that carry one, and adds nothing if the bridge is already there.");

            Full(list, "oneclickwizard.action.fmodbridge", "FMOD Bridge",
@"Lets this character speak lines played through FMOD. FMOD plays the voice outside Unity's audio, so without the bridge the character has nothing to follow. With it, the bridge is the character's Voice Source, and the character speaks a line for as long as its voice sounds and holds where it is through a pause.

Your game plays a line through the bridge by its key, or plays an event itself and has the bridge follow it. The documentation's FMOD page shows both.

It goes beside the FaceCue Brain. It is offered while FMOD for Unity is in the project, and adds nothing if the bridge is already there.");



            Full(list, "facecuebraineditor.facial_timestep", "Facial Timestep",
@"The clock the whole face runs on. What a character does depends on how much time has passed, not on how often the machine asks, so a line you tuned on your machine looks the same on a player's.

## The two rates
- **Calculation Rate**: how many times a second the face decides what it is doing.
- **Output Rate**: how many times a second the finished face is written to the character. This is the one that costs, and it costs more on a bigger rig. **Display** writes on the screen's own frames, which suits a headset.

## Also here
- **Smoothing**: eases the face between writes.
- **Variation**: whether copies of one character move in step or each in their own way.
- **Solve Schedule**: where FaceCue calculates the character, when in the frame it writes the result, and the conflicts that timing can cause with other components.
- **Optimization**: spends less on a character that is far away or out of sight. The FaceCue Resolver has an Optimization section of its own, for settings that change the work done each frame without changing the face.

## When should you touch this?
- **Most characters**: leave it alone.
- **A character costs too much**: lower the **Output Rate** first. At 30 it looks almost indistinguishable from higher rates, even at relatively close range.
- **The mouth looks soft on quick dialogue**: raise the **Calculation Rate**.

See One Clock in the documentation.");

            Full(list, "facecuebraineditor.solve_schedule", "Solve Schedule",
@"Where FaceCue calculates this character, and where in the frame it writes the result. The face looks the same on every choice.

## Solve
- **Main Thread**: everything happens inside the character's own LateUpdate, in the order Unity updates the characters.
- **Worker Threads**: the character is calculated on worker threads, in parallel with the main thread, which is where the saving is, and **Apply At** says where the result is written.

## Apply At
- **At Character LateUpdate**: written in the character's own LateUpdate, so the result lands where Main Thread's does.
- **After Every LateUpdate**: written once the project's other late updates have run. Also where At PostLateUpdate lands when the engine's loop cannot carry its step.
- **At PostLateUpdate**: written early in Unity's PostLateUpdate phase, just before the engine prepares its meshes for drawing, and the one that gives the main thread the most time back.

Auto picks for you on both rows.

## When should you touch this?
- **A script of yours reads or writes this character's bones in a late update**: Main Thread, or At Character LateUpdate, keeps the order you had. On the later choices read FaceCue's result from the Resolver's post-resolve event rather than from your own late update, pass the rotation of a bone FaceCue also moves to FaceCue with PushBone instead of setting it yourself, or set it before FaceCue reads the rig. See Reading and Writing Alongside FaceCue in the documentation.
- **Everything else**: leave it alone.

## Conflicts
- **Conflict Resolutions**: **Run Unity Constraints After FaceCue** and **Run Unity Audio After FaceCue**, for the whole project. Unity runs its constraints before FaceCue's update on every choice above, and places its sounds before it on At PostLateUpdate, so a constraint or a sound that follows one of this character's bones misses FaceCue's motion unless the matching switch is on.
- **Write Conflict Detection**: measured while you play. FaceCue tells you when another script moved one of this character's bones while FaceCue was working on it, or asked about the character before FaceCue had finished it, one card for each. What the last play found stays until the next play starts. **Report Conflicts** also writes each to the Console, once.
- **Conflict Assessment**: predicted from the open scenes. FaceCue looks for components that may read one of this character's bones before FaceCue's result lands, or write over what FaceCue drives, one card for each kind it finds. **Rerun Assessment** looks again, and **Restore Dismissed** brings back what you dismissed.
- Every card's **See Options** explains what was found and what you can do about it.

## Also here
- The reason a character runs on the main thread despite its setting, when one applies, and where its result lands when the engine's loop cannot carry FaceCue's step.");

            Full(list, "facecuebraineditor.look_target_timing", "Look Target Timing",
@"When this character reads where its look target is. One row for ordinary targets, one for a target that is part of another FaceCue character, such as its eye or its head.

## Sampled
The target is read where it was drawn on the previous frame, after everything in the scene has moved. Every character sees the same positions whatever order they update in, and a look at another character lands where that character's face is drawn. A moving target trails the look by one frame, though a new look starts from where its target stands.

## Live
The target is read as it stands when this character's facial update begins. A frame fresher, and where that is depends on the script order and on the Solve Schedule, so a look at one of another FaceCue character's bones can land a few degrees off where it is drawn. A look set with SetLookTargetCharacter, or by a look target source that names a character, always reads where that character was drawn. Kept for compatibility.

Auto picks for you on both rows.

## When should you touch this?
- **Most characters**: leave it alone.
- **A target your own script moves late in the frame, and the look must not trail it**: Live on the first row.");

            Full(list, "facecuebraineditor.reappearance_animation_guard", "Reappearance Guard",
@"Keeps the character's pose consistent when it suddenly comes back into view, such as after a camera cut or a teleport.

While nobody sees a character, Unity can stop animating its body to save work, and most imported characters are set up that way. Coming back into view, the character can then show its plain animation pose for a frame and snap back on the next. The guard stops that, including for a character a follow camera brings back.

## Auto
Chooses between Minimal and Full for each character, by what it needs and how far it is from the camera. How near still counts is the **Full Range**, set for each kind of screen: headset, desktop and mobile.

## None
No guard.

## Minimal
Covers just the frame the character comes back on. Needs a camera for FaceCue to watch: Source, under Facial Timestep > Optimization, set to Main Camera or Custom Cameras.

## Full
Covers any way back into view, at a little more cost while the character is out of view. Needs the Visibility Freeze.

## When should you touch this?
- **Most characters**: use **Auto**.
- **Missed Reappearances keeps counting**: pick **Full**.
- **A character whose Animator always animates**: leave it as it is, the guard stays out of the way.");

            Full(list, "facecuebraineditor.animator_coexistence", "Animator Coexistence",
@"How FaceCue shares the character with your animation. Your animation keeps playing and FaceCue performs on top of it: a head the animation turns still turns, and a look, a breath or a nod is added to that motion rather than written over it.

## What is here
- **Ownership**: who holds what when your animation and FaceCue could both claim it. **Bones**: who holds a bone, and how it is handed back. **Blendshapes**: whether FaceCue performs on top of your animation's blendshapes where both move the same one, and how the two combine.
- **Smoothing**: evens out animation that reaches a bone in small steps, so FaceCue's motion does not step with it. A real jump, such as a cut or a teleport, still lands at once.
- **Animated Eyes**, once the character has an Eyes driver: whether the eyes step aside for an animated glance, or keep looking where the character decides.
- **Reappearance Guard**: keeps the character's pose consistent when it suddenly comes back into view.

## Blendshapes
FaceCue moves only the blendshapes its drivers drive, and leaves every other one to your animation. Where both move the same shape, **Other Animation** decides whether FaceCue performs on top of your animation's value or replaces it.
- **Auto** performs on top of your character's own animation, and of a Timeline watched by a **Director Watcher**, and only looks on a character that has some.
- **Force On** reads every shape FaceCue moves, at a small cost on every frame. It is intended for animation from anywhere else, such as a third-party plugin, asset or script, or a Timeline with no Director Watcher, which Auto cannot see. A script of your own can instead register a channel for the shapes it sets, which reads only those shapes.
- **Force Off** never looks, and FaceCue's value shows on every shape it moves.

The dot beside **Other Animation** shows what FaceCue does now: green while it builds on your animation, gray while it doesn't, yellow while it builds on an animation it couldn't check, to be safe, and red when a Timeline moves this face with no Director Watcher. Hover it for the details, and press the button beside it to check again.

**Combine** sets how the two meet where a FaceCue driver such as Speech also moves the same shape.

## When should you touch this?
- **Most characters**: leave it alone. None of it needs setting up.
- **Your animation carries part of the face**: turn off the FaceCue drivers that would fight it, usually **Speech** and **Emotion**, and keep the rest. The eyes and the breathing then play on top of your animation.
- **A third-party plugin, asset or script sets face shapes**: set **Other Animation** to **Force On**.
- **A Timeline animates the face**: give its director a **Director Watcher**, or set **Other Animation** to **Force On**.

See Animator Coexistence in the documentation.");

            Full(list, "facecuebraineditor.drivers", "Drivers",
@"Which drivers the character carries. Each chip is one of them, **Speech**, **Prosody**, **Emotion**, **Eyes** and **Breath**.

## Reading it
- **A lit chip**: the driver is on the character.
- **A dim chip**: it is not, and it can be added from here.

## When should you look here?
- **A part of the face never moves**: check its driver is here first. A part with no driver behind it simply never moves.");

            Full(list, "facecuebraineditor.behavior", "Behavior",
@"What the character currently believes about itself, as live readouts, with a few settings beside them.

## Reading it
- **Gaze State**: what the eyes are doing, and why.
- **Mental State**: what the character is thinking and how worked up it is, read from the emotions it feels and the moments flagged in its clip. These are the values that slow its blinking or widen its pupils.
- **Conversant State**: whether it is **Talking**, **Listening** or **Idle**. Idle motion, breathing and head movement all shift with it.

## Settings
- **Allow Gaze Target Tracking**: the master switch for following a target. Off, the character tracks nothing at all, whatever its source or overrides say, and those are left exactly as they are. On again, it picks its target straight back up. Blinking and the eyes' idle motion carry on either way.

## When should you look here?
- **A character behaves oddly**: check whether it is in a state you did not expect. It is the fastest way to tell.

See Mental State in the documentation.");

            Full(list, "facecuebraineditor.npc_setup", "Setup",
@"The facts every driver agrees on, worked out once and correctable by hand.

## What is here
- **Auto Setup Character**: fills in everything below. Start here.
- **Core References**: the root FaceCue searches from, which way the character faces, the head bone, the bones a look and a breath move, and the hands kept in place when the body turns to look.
- **Conversant Components**: the Speaking and Listening pieces every character carries.
- **World Inputs**: what your game tells the character, such as what it looks at, whether it is being spoken to, how hard it is working and how bright the scene is. A source keeps each one up to date, or your code sets it, so an empty source slot is fine when code supplies that value.
- **Blendshape Census**: which of the character's blendshapes actually move.

## The driver groups
**Speech**, **Prosody**, **Breath**, **Emotion** and **Eyes** are simplified mirrors of settings that live on each driver, gathered here for convenience so a character can be set up from one place. A change here is a change on the driver. Each driver's own inspector holds the full set, with more detail.

## When should you touch this?
- **A new character**: run **Auto Setup Character**.
- **It looks wrong by a fixed amount**: check which way it faces here before tuning anything. A wrong frame looks like a broken driver.
- **A setting you need is not here**: open the driver itself. Setup mirrors only the key ones.");

            Full(list, "facecuebraineditor.blendshape_census", "Blendshape Census",
@"Measures which of the character's blendshapes actually move geometry, so the ones that move nothing are never driven. Exported characters often carry every blendshape on every mesh, a mouth blendshape on the boots as well as the face, and driving those costs time for nothing.

## Reading it
- **Alive**: moves geometry.
- **Dead**: moves nothing.
- **Per Renderer** and **Per Driver**: where the cost is going. The maps under Per Driver add up to more than **All Drivers**, since a blendshape two maps bind is work for both.

## When should you touch this?
- **A new character**: run it, or let the **OneClick Wizard** run it.
- **After you change the rig**: run it again.

A stale census cannot break a character. Anything it has not measured is still driven, so an out-of-date one only loses the saving.");



            Full(list, "speechdriver.mode", "Mode",
@"Where the mouth's instructions come from. A character is in one mode at a time.

## Speech Mode
- **Baked Phoneme**: the cues from a bake. The most accurate, and the one to build around for dialogue you have.
- **Live Viseme**: live recognition, from a microphone or from a clip with no bake behind it. **Viseme Source** picks the recognizer, either Meta's, which ships inside FaceCue and is built for you when you enter Play mode, or one of your own.
- **Live Amplitude**: the loudness of the audio alone. The least setup, and it runs wherever audio can be read, a browser build included.
- **Disabled**: the mouth is left to whatever else drives it.

## The Fallback Chain
A mode cannot always run. A clip may have no bake, or a platform may not run Live Viseme. Rather than stopping, the character works down the **Fallback Chain** until a mode can play the line, so the mouth is roughly right instead of still. The Console says so whenever it happens, and why.

## When should you touch this?
- **Dialogue you have recorded**: use **Baked Phoneme**, and bake every clip.
- **A microphone, or lines you cannot bake**: use **Live Viseme**.
- **A browser build, or the least setup**: use **Live Amplitude**.
- **A fallback does not suit the character**: reorder the **Fallback Chain** or take that tier out.");

            Full(list, "speechdriver.references", "References",
@"The assets each mode reads, in a group per mode.

## What is here
- **Baked Phoneme** and **Live Viseme**: the character's **Viseme Map**, the mouth shape for each viseme on this rig. The two modes share it, so editing one edits it for both.
- **Live Amplitude**: the **Amplitude Rig Map**, the recipes it steps through as the voice gets louder.
- **Renderer Groups**: keeps this driver off a mesh another driver still uses.

## When should you touch this?
- **A new character**: let the **OneClick Wizard** fill these in.
- **A mouth shape looks wrong**: reshape it in the **Face Rig Designer**.");

            Full(list, "speechdriver.baked.speaker_delivery", "Speaker Delivery",
@"How this character speaks, as distinct from what it says. It gives two characters different mouths on the same line, and it is the first place to go when a character sounds right and looks wrong.

## Style
The quick way in. **Neutral**, **Casual**, **Articulate**, **Intimate** and **Projected** are each a whole way of speaking in one pick, from a relaxed mumble to a voice carrying across a room. Move anything a style set and the row reads **Style (Drifted)**.

Every style but Neutral is marked **(Experimental)**: its exact recipe has had less testing than the rest of FaceCue.

## The levers underneath
- **Coarticulation Smearing**: looser and more casual, or more deliberate.
- **Enunciation**: a softer or a crisper read.
- **Articulation Colour**: the speaker's habit. **Warmth** carries the mouth forward and rounder, or wide and brighter. **Boldness** is how much the speaker commits to every word.

None of these changes which phonemes are in a line, only how it is spoken.

## When should you touch this?
- **Every new character**: pick a **Style**, and treat it as a strong first move.
- **Close, but not quite them**: move a lever.
- **The whole mouth is too big or too small**: adjust **Master Gain**.");

            Full(list, "speechdriver.baked.timing", "Timing",
@"When each shape happens against the voice. A real mouth sets up a moment before the phoneme, so FaceCue starts each shape slightly early.

## When should you touch this?
- **Most characters**: leave it alone.
- **The mouth reads as late**: raise **Offset (ms)**.
- **It runs ahead of the voice**: lower it.

See Anticipation in the documentation.");

            Full(list, "speechdriver.baked.coarticulation", "Coarticulation",
@"How the shapes run into each other. Every phoneme is shaped by the ones around it, and the mouth is already moving toward the next while it makes this one. That is the difference between speech and a puppet cycling through poses.

FaceCue blends each phoneme with its neighbours following a widely used model for coarticulation.

## When should you touch this?
- **Most characters**: leave it on and alone.
- **A character should read looser or more deliberate**: go to **Speaker Delivery** first.
- **To see what it does**: switch **Coarticulation** off. Nothing blends, and every change becomes a hard cut. The Cue Clip Composer's **Activation** rows show the same on a line.

See Coarticulation in the documentation.");

            Full(list, "speechdriver.baked.articulation", "Articulation",
@"How far each phoneme goes, and the rules that keep speech readable when blending alone would smooth it into mush.

## What is here
- **Gain Signals**: how loud each phoneme was, and how much it stood out from the line around it.
- **Phonetic Rules**: phonemes that have to land, such as the lips closing where a word needs it.
- **Stress & Effort Modulation**: the rhythm of stressed syllables, and bigger movement on a more forceful delivery.
- **Base Pose**: the least of each shape speech will let it show.

## When should you touch this?
- **Most characters**: leave it alone. The rules are tuned per language.
- **Quiet phonemes go slack**: turn on **Use Minimum Spoken Pose**, under **Base Pose**.");

            Full(list, "speechdriver.baked.intra_speech_residual", "Intra-Speech Residual",
@"What the mouth does in the small silences inside a line, a breath between clauses or a pause for effect. A real mouth does not reset in each one. It keeps a trace of the shape it just made and carries it into the next word, so the line holds together as one thought.

## Mode
How much of that trace stays, from least to most:
- **None**: the mouth drops through the pause.
- **Fade**: the shape eases away.
- **Hold And Fade**: it holds for a moment, then eases away.
- **Hold**: it stays until the next word.

## De-articulation
Shown on **Fade**. **Waypoint** is where the shape settles before it fades. **Spoken** fades straight from the shape as it was said. **Base** first softens into a resting version of it, a gentler letting go.

## Fade
- **Target**: where the fade ends. **Neutral** lets the trace go completely. **Base** stops at a resting version of the shape, so the mouth never quite goes slack.
- **Reference Tail (s)**: how long you want the longest tail to be, the time the slowest phoneme takes to fade. FaceCue sets each phoneme's own tail from it, by its character, so a quick one lets go sooner.

## When should you touch this?
- **Most characters**: leave it as it is.
- **The mouth drops shut in every pause**: move **Mode** toward **Hold**, or set the **Fade** group's **Target** to **Base**.
- **It looks frozen through a long pause**: move **Mode** toward **Fade**, or shorten **Reference Tail (s)**.
- **Pauses let go too abruptly**: lengthen **Reference Tail (s)**, or set **Waypoint** to **Base**.

See Between the Words in the documentation.");

            Full(list, "speechdriver.baked.inter_speech_postures", "Inter-Speech Postures",
@"What the mouth does around a line: as it ends, between lines, and just before the next.

## Sustain Spoken
Holds the mouth for a beat after the last word, then lets it go, so the character looks like someone who just finished talking rather than someone switched off.
- **Pose**: how it lands. **Spoken** holds the last shape exactly as it was, a literal ending. **Base** eases into a resting version of it, a softer settle.
- **Hold (s)** and **Fade (s)**: how long it holds, then how long it takes to let go.

## Standby
How the mouth sits while nothing is being said. **Neutral** returns to the character's resting face. **Hold** gives it a relaxed ready pose instead, and **Fade** settles into that pose, keeps it for **Hold Duration (s)**, then lets it go over **Fade Duration (s)**.

## Prepare
In the silence just before a line, the mouth eases into a ready shape, so the character looks about to speak rather than starting from nothing. **Fade In (s)** is how long the easing takes, and **Hold (s)** how long it rests there before the first phoneme. A short silence trims the rest first, so the motion itself stays whole.

## Ready
A pose your own code calls up while the character waits for its turn, such as while the player picks a reply it will answer. The mouth holds it until the line starts, then gives way to speech on its own. **Source** is what it holds: a faint version of what the character last said, or the **Inter-Speech Standby** pose.

## When should you touch this?
- **Most characters**: leave it alone.
- **The mouth lets go too soon after a line, or lingers**: change **Hold (s)** or **Fade (s)** under **Sustain Spoken**.
- **You want a ready pose of the character's own**: shape the **Inter-Speech Standby** recipe in the **Face Rig Designer**, then set **Standby** to **Hold** or **Fade**. Keep it gentle, since it is on the face whenever the character is quiet.
- **A line starts from a dead mouth**: turn on **Prepare**.
- **A skipped line should read as a clean break, not two lines running into each other**: set **Mode** under **Interruption** to **Clear**.
- **A character waits its turn in a conversation**: call up **Ready** from your dialogue code.

See Between the Words in the documentation.");

            Full(list, "speechdriver.baked.non_speech_sounds", "Non-Speech Sounds",
@"How the mouth plays the sounds a transcript writes that are not words. Laughs are the first.

## Laughs
A laugh is often much quieter than the words around it, so a mouth that only followed the loudness would barely open on a soft one. **Minimum Opening** keeps a laugh open apart from speech, so holding a laugh open never makes the words any bigger. It also keeps the mouth parted in the breaths between a laugh's pulses, so a long laugh never shuts.
- **None**: the laugh follows its loudness alone.
- **Built-In**: FaceCue's own minimums for a laugh, a chuckle and the breaths between.
- **Custom**: your own, with **Laugh (%)**, **Chuckle (%)** and **Breath (%)**. A chuckle's shape is smaller than a laugh's, so the same value opens it less.

A laugh's first pulse follows its loudness as it sounds, so the mouth opens with the laugh and not ahead of it. Over the next few pulses the laugh settles into a steadier rhythm that rides through the dips between its bursts. **Start Curve**, **End Curve** and **Pulses to Settle** shape that, and a new laugh, or a pause inside one, starts it over.

## When should you touch this?
- **Most characters**: leave it alone.
- **Soft laughs barely move the mouth**: use **Custom** and raise **Laugh (%)** or **Chuckle (%)**.
- **Every laugh opens wide, even a quiet one**: use **Custom** and lower them, or use **None**.
- **The mouth shuts between a laugh's pulses, or never closes at all**: use **Custom** and raise or lower **Breath (%)**.
- **A long laugh looks jittery, or too stiff**: lower or raise **End Curve**.

See Laughs on the Baked page in the documentation.");

            Full(list, "speechdriver.organic_variation", "Organic Variation",
@"Small living variation, so a held phoneme never freezes and the same one twice is never quite the same, because a real mouth never is. Two copies of one character never vary in unison.

## When should you touch this?
- **Almost never**: it is a small effect, the kind nobody notices until it is switched off.");

            Full(list, "speechdriver.output_smoothing", "Output Smoothing",
@"The last polish on each shape before it reaches the face, easing out any step the stages before it left behind. On Live Amplitude it also eases the hand-off from one loudness band's recipe to the next, so the mouth does not jump as the voice gets louder or quieter.

## Rate Limiter or Smoother
The two methods give the mouth a different feel.
- **Rate Limiter**: only steps in when a shape changes faster than it allows. Holds stay crisp and every phoneme lands where it should, so it reads articulate and precise, with the quickest moves sometimes a touch mechanical.
- **Smoother**: eases every shape toward where it is going, all the time. The mouth reads rounder, softer and more fluid, a relaxed delivery, at the cost of a little lag and some snap on quick closures.
- **Smoother Polish**, on **Rate Limiter**: lays a light touch of the Smoother over the limiter, rounding off its quickest moves while its holds stay crisp.

## When should you touch this?
- **Most characters**: leave it alone.
- **The mouth looks sluggish on fast speech**: use less of it. More smoothing is softer, but slower to respond.
- **You want a softer, more relaxed mouth**: switch the method to **Smoother**.
- **Crisp, but the quickest moves look mechanical**: turn on **Smoother Polish**.");

            Full(list, "speechdriver.liveviseme.timing", "Timing",
@"When each shape happens against the voice. A real mouth sets up a moment before the phoneme, so FaceCue starts each shape slightly early.

## When should you touch this?
- **Most characters**: leave it alone.
- **The mouth reads as late**: raise **Offset (ms)**.
- **It runs ahead of the voice**: lower it.

Only a line played from a clip leads. A microphone cannot be heard ahead of what it picks up, so a microphone line has no lead.

See The Mouth Leads the Phoneme in the documentation.");

            Full(list, "speechdriver.liveviseme.coarticulation", "Coarticulation",
@"How live recognition's shapes become movement, and how strongly a shape has to register before it moves the mouth.

## When should you touch this?
- **Most characters**: leave it alone.
- **The mouth flickers on noise**: raise **Viseme Activation Threshold**.
- **Quiet speech barely moves**: lower it.");

            Full(list, "speechdriver.liveviseme.articulation", "Articulation",
@"How far each shape goes, and what keeps it readable.

## What is here
- **Gain Signal**: how loud the voice is, which sets how far the mouth opens.
- **Phonetic Rules**: the lips closing where a word needs it.
- **Base Pose**: the least of each shape speech will let it show.

## When should you touch this?
- **Most characters**: leave it alone.
- **Quiet phonemes go slack**: turn on **Use Minimum Spoken Pose**, under **Base Pose**.");

            Full(list, "speechdriver.liveamplitude.timing", "Timing",
@"When the mouth responds to the voice, when it rests, and whether it leads the sound.

## When should you touch this?
- **Most characters**: leave it alone.
- **Room noise keeps the mouth moving between lines**: raise **Silence Threshold**.
- **The quietest words stop reaching the mouth**: lower it.
- **The mouth jitters, or misses the start of words**: adjust **Audio Update Delay (s)**, how often the loudness is read. Raise it for less jitter, lower it to catch each word's start.
- **The mouth trails the voice**: turn on **Use Anticipatory Offset**, so each shape starts forming just before its sound. **Offset** sets how far ahead, and **Coarticulation Window** how softly neighbouring shapes blend. A microphone always follows the voice as it is heard.");

            Full(list, "speechdriver.liveamplitude.transitions", "Transitions",
@"How the mouth eases as the voice gets louder and quieter, and as it steps from one loudness band's recipe to the next. A recipe set to **Driver Global** uses these, and a recipe with smoothing of its own ignores them.

## Smoothing Mode
- **Symmetric**: one **Smoothing (s)** for opening and closing alike.
- **Attack Release**: separate times, **Attack (s)** for opening and **Release (s)** for closing, the natural shape for a voice that comes on quickly and trails off slowly.

## When should you touch this?
- **Most characters**: leave it alone.
- **The mouth snaps open and shut, or jitters**: lengthen the times.
- **It lags behind the voice, with a dubbed feel**: shorten them.");

            Full(list, "speechdriver.liveamplitude.gain_signals", "Gain Signals",
@"The readings the mouth's strength is built from.

## What is here
- **Loudness Signal**: how loud the voice is right now. It decides how far the mouth opens.
- **Prominence Signal**, where it is shown: splits the mouth, so its quicker lip shapes follow the brightness of the voice while its heavier jaw shapes keep following loudness. It only acts on a rig whose mouth setup separates the two. A rig that drives every shape together is left unchanged.

## When should you touch this?
- **Most characters**: leave it alone.
- **A quiet voice barely moves the mouth, or a loud one pins it open**: press **Suggest Voice Level** under **Voice Level** on the Speaker Context, or set its **Source** to **Clip** so each line measures itself. **Suggest Prominence Range** fits the lips' range.
- **The movement is right but too big or too small overall**: that is **Master Gain**, not this.");

            Full(list, "speechdriver.liveamplitude.amplitude_prosody", "Amplitude Prosody",
@"How a live line moves the head as well as the mouth. With no baked motion to read, the head and brows follow the loudness of the voice. It applies to Live Viseme lines as well.

## When should you touch this?
- **The head nods too much or too little**: adjust **Head Vertical Amplitude Scale**.
- **It drifts side to side too much or too little**: adjust **Head Horizontal Amplitude Scale**.
- **The brows, or the rest of the head**: those settings are on the **Prosody** driver.

See Emphasis & Prosody in the documentation.");

            Full(list, "speechdriver.optimization", "Optimization",
@"Settings that trade a little precision or memory for less work, for projects that need every millisecond. Most characters never need them.

## Voice Model Warm-Up
When Live Viseme's voice model loads. It is one setting for the whole project, so changing it on any character changes it for all of them.

## When should you touch this?
- **Most characters**: leave all of it alone.
- **A scene start hitches**: set **Load** to **At Chosen Scene** and pick a loading screen or a title menu, somewhere the player already waits. Only a scene in the build can be picked, and with none there the first scene loads it.
- **The project never uses Live Viseme**: take it out of your characters' **Fallback Chains**, and no scene loads the model.

See Performance in the documentation.");

            Full(list, "speechdriver.composition", "Composition",
@"How speech shares the face with the other drivers.

## What is here
- **Speech**: how much of the face speech takes while the character speaks.
- **Residual**, on Baked Phoneme: how much it keeps in the trace between words and after a line.
- **Ready**, on Baked Phoneme: how much the ready pose takes.

## When should you touch this?
- **Most characters**: leave it alone.

See The Resolver in the documentation.");

            Full(list, "speechdriver.controls", "Controls",
@"Buttons for testing the driver in the editor.

## What is here
- **Setup Speech Mode**: brings the chosen Speech Mode up now. **Restore Default** takes it down again.
- **Clear Cache**: drops the cues the character has loaded, so they are read again on the next line.
- **Open Cue Clip Composer**: opens the composer with this character already assigned.
- **Fire Ready Pose** and **Release Ready Pose**, in Play mode: show the ready pose and let it go.

## When should you touch this?
- **You re-baked a clip with the scene open**: press **Clear Cache**.
- **You are shaping the ready pose**: check it with **Fire Ready Pose** in Play mode.");

            Full(list, "speechdriver.internal_status", "Internal Status",
@"Live readouts of what the driver is doing right now.

## Reading it
- **Mode**: the mode actually running, which may be a fallback rather than the one you chose.
- **Clip ID**, **Viseme**, **Cue** and **Intensity**: the line playing, and what it is asking of the mouth.
- **Unused Live Modes**: whether each live mode is paused.

Live Amplitude and Live Viseme add readouts of their own.

## When should you look here?
- **A line plays in a mode you did not expect**: check **Mode** first.
- **The mouth does not move at all**: check that a clip is playing and what **Intensity** reads.
- **Active reads Not running on Live Amplitude**: check that an **Amplitude Rig Map** is assigned under **References**.");



            Full(list, "speakercontext.references", "References",
@"Where this character's voice comes from.

## What is here
- **Audio Source**: the Audio Source that plays this character's voice. FaceCue watches it to know when a line starts and stops. The **OneClick Wizard** can create one and assign it here. Left empty, the character uses an Audio Source on its own object, if it has one.
- **Live Mic**, in Play mode: shows when the voice comes from a microphone, and which one.

## When should you touch this?
- **A new character**: let the **OneClick Wizard** assign the **Audio Source**.
- **The voice plays from another object**: assign that object's Audio Source.

See Playing It Back in the documentation.");

            Full(list, "speakercontext.voice_level", "Voice Level",
@"How loud this character's voice usually is. The live speech modes read the voice against it, so a quiet recording and a loud one move the face alike.

## What is here
- **Source**: where that loudness comes from. **Character** uses the values stored on this character, **Clip** has each line measure its own recording as it starts, and **Live** follows the voice as it plays. **Auto** is FaceCue's choice, preferring the Character values.
- Under it, the clip the Character values were suggested from, or **Typical values** until one is.
- **Suggest Voice Level**: suggests this character's values from a sample clip of its speech.
- **Typical Loudness** and **Background Noise**, in Expert: the stored values themselves.
- **Unreadable Clip Fallback**, in Expert, under **Source** when it is **Clip**: what a line FaceCue can't read uses instead, the **Character** values or **Live**, which follows the voice as it plays.

## When should you touch this?
- **A quiet recording barely moves the mouth, or a loud one pins it open**: press **Suggest Voice Level** with a clip of this character, or set **Source** to **Clip**.
- **Lines recorded at different levels**: set **Source** to **Clip**, so each line measures itself. The head, brows and breathing follow it too.
- **Clip, with clips FaceCue can't read heard through Listen To Playback or Listen To Scout**: set **Unreadable Clip Fallback** to **Live**, so those lines follow the voice too.
- **A microphone**: **Live** follows the voice as it comes in.");

            Full(list, "speakercontext.talking_detection", "Talking Detection",
@"Whether the character is speaking right now. This is where that one fact comes from, and everything that changes while a character speaks, how often it blinks, how its eyes move and how it breathes, starts from it. The **Conversant State** builds on it.

## Detection
- **Clip Playback**: speaking the whole time a voice clip plays, pauses included.
- **Amplitude**: speaking whenever the voice is louder than a level. It needs no clip, but a loud laugh or cough counts too.

## When should you touch this?
- **Most characters**: use **Clip Playback**.
- **No voice clip plays on this character**: switch to **Amplitude**, which listens to the audio itself.

See Speaking & Listening in the documentation.");

            Full(list, "speakercontext.cue_loading", "Cue Loading",
@"Where this character finds the cues for each line. A bake writes a cue file, and the character reaches it through a Cue Registry or through Addressables.

## Cue Backend
Shown once the Addressables package is installed, with a **Registry** and an **Addressables** group under it, each shown while the backend can use that route, and **On First Load** below them. Without the package, every character loads through the registry, and its rows sit directly under Cue Loading.
- **Auto**: the Cue Registry first, then Addressables for any clip the registry does not hold.
- **Registry**: the Cue Registry only.
- **Addressables**: Addressables only.

It is greyed during play, since the character picks its route once, at its first line.

## Registry
- **Cue Registry**: the registry this character looks its clips up in. Left empty, the character finds a clip in any registry under Resources.
- **Cue Registry Scope**, once a registry is assigned: what happens to a clip that registry does not hold. **Exclusive** leaves it unresolved, so the character only ever uses the assigned registry. **Preferred** goes on to any other registry under Resources.

## Addressables
- **Phoneme Cue Prefix** and **Emotion Cue Prefix**: a start every cue address shares, when your project has one. The baker's **Add To › Addressables** gives each cue the clip's name with _phonemes or _emotions on the end, which needs no prefix.
- **Retain Bundle After First Load**: keeps loaded cue data in memory, so each new line does not load it again.

A project that files its cue addresses under a folder of its own sets that folder as the prefix:

```
Address              VO/Mara/greeting_phonemes
Phoneme Cue Prefix   VO/Mara/
```

## On First Load
How a line's cues load when it plays, if they have not loaded yet: a Cue Registry's streamable group, or the line's files through Addressables. Loading is quick, too quick to notice on most devices, but on very low-end or older mobile devices, or a busy one, or when the files come from a server, it can show as a stall on that line's first frame. **Wait To Load** loads the cues on the line's first frame, and the sound waits with it, so the face is in step from the start. **Delay the Audio** loads them without holding up a frame, and the line's sound waits for them, so the face is in step from the start and the line starts a moment late. **Load In Background** loads them without holding up a frame, and the face joins a moment later, at the right point in the line and fully in step from there. **Auto** waits to load in the editor and loads in the background in a player.

## When should you touch this?
- **Most projects**: use **Auto**, and leave **Cue Registry** empty. The registry is the faster route, and the gap grows with the number of clips.
- **Content that must not pick up cues from elsewhere**, such as a downloadable pack: assign its registry and set **Exclusive**.
- **A character with its own registry that should still find shared lines**: set **Preferred**.
- **Your project already loads everything through Addressables**: set **Addressables**.
- **On a very low-end or older mobile device, a line's first frame stalls when its cues load**: set **On First Load** to **Auto**, **Load In Background** or **Delay the Audio**, or load the group ahead of time, when its scene starts, from a script or with the Preload Cue Groups On Load example.
- **Cue files served from a server**: keep **On First Load** on **Auto** or **Load In Background**, or load them ahead with the Preload Addressable Cues On Load example.
- **Every line must have the face in step from its very first frame**, on any device: set **On First Load** to **Wait To Load**, or to **Delay the Audio** if the game must not wait for it.
- **A line stalls as it starts, on Addressables**: turn on **Retain Bundle After First Load**, or preload your cue Addressables group when the scene loads.
- **A line plays with a still mouth**: check the Console for **Cue Data Not Found**, which names the clip and every place it looked.

See The Cue Registry and Addressables Instead in the documentation.");

            Full(list, "speakercontext.controls", "Controls",
@"Buttons for testing the voice side of this character in the editor.

## What is here
- **Clear Cue Cache**: drops the cues this character has loaded, so they are read again on the next line.
- **Reset Clip Tracking**: treats the clip that is playing as just started, so the face picks it up from a clean slate.

## When should you touch this?
- **You re-baked a clip with the scene open**: press **Clear Cue Cache**.
- **You want to replay a line from the start for the face**: press **Reset Clip Tracking**.");

            Full(list, "speakercontext.internal_status", "Internal Status",
@"Live readouts of the voice side of this character.

## Reading it
- **Playing**, **Clip ID** and **Audio Time**: the line playing, and how far in it is.
- **Cache Size**: how many clips' cues this character is holding.
- **Phoneme Cues** and **Emotion Cues**: whether the line playing has its cues loaded.
- **Subscribers** and **RMS**: how many parts of FaceCue are reading the live audio, and how loud it is.

## When should you look here?
- **A line plays with a still mouth**: check that **Phoneme Cues** reads loaded. If it does not, the cues for that clip were not found.
- **Live Amplitude does not move the mouth**: check that **Subscribers** is above zero and **RMS** moves while the line plays.");



            Full(list, "listenercontext.demeanor", "Listener Demeanor",
@"The demeanor this character shows while someone else speaks to it, and while it waits for the player to pick a reply. Its face drifts through a palette of emotions, holding each a while, so it reads as a person paying attention rather than a face on hold.

## What is here
- **Listening Demeanor Palette**: plays while somebody else is speaking to the character.
- **Awaiting Response Demeanor Palette**: plays while the character waits for a dialogue choice.
- **Default Blend Mode**: how a demeanor meets the mood the last emotion left behind. **Replace** lets the palette take the face on its own, and **Additive** layers it on top. A palette can override this for itself.

Both step aside while the character speaks, and pick up again with a fresh emotion once the line ends.

## When should you touch this?
- **Most characters**: leave the shipped palettes as they are. The listening one leans on focused, curious and sympathetic, the awaiting one on anticipation.
- **A character with a temperament of its own**: edit the palettes, entry by entry.

Which state the character is in comes from your game, through the **Dialogue State** world input on the Brain.

**Listening Gestures**, below, is the other half of listening: the demeanor is what a listening face does, the nods are what its head does.

See Demeanor Palettes in the documentation.");

            Full(list, "listenercontext.listening_nods", "Listening Gestures",
@"The small nods a listener gives while somebody else is talking. A character that holds perfectly still while it is being spoken to reads as absent, even when its eyes are alive, and these nods are the plainest sign that somebody is being listened to.

This is where the character decides **when** to nod, and what a nod **looks like** can be set here too. Those rows belong to the Eyes driver, which is what moves the head, so a change made on either one shows on both.

Nods only come while the character is listening. One while it talks or idles would read as a tic rather than attention, so nothing here can produce one.

## What is here
- **Nodding**: **None** means the character only nods when your own code asks it to. **Ambient** means it also nods by itself while listening, without answering anything the other speaker said in particular.
- **Typical Gap (s)**: the typical time between them, with half the nods coming sooner and half later. A nod has to land inside the line being spoken to read as a response to it, so judge this against how long your characters actually listen for.
- **Gap Unevenness (%)**: how irregular the spacing is, which is what keeps the nods from arriving on a metronome.
- **Nod Shape**: how deep a nod goes, how long it takes, and how the character varies them.
- **Underlying Sway**: how much of the head's idle drift runs underneath the nods.

Everything below **Nodding** greys out while it is **None**. A nod your code asks for still uses **Nod Shape**, and you can tune it on the Eyes driver.

## When should you touch this?
- **A character who is listened to on camera**: set **Nodding** to **Ambient**.
- **Most lines pass without a nod**: **Typical Gap (s)** is longer than your lines are.
- **The nodding reads as agreeing with every word**: lengthen **Typical Gap (s)**.
- **Your game knows when the character should nod**: leave **Nodding** at **None** and ask the Eyes driver for one. It is built from the same shape, so it looks like a nod the character gives on its own.

See Listening Gestures in the documentation.");

            Full(list, "listenercontext.internal_status", "Internal Status",
@"Live readouts of the listening side of this character.

## Reading it
- **Dialogue Source**: what tells the character the state of the conversation, or **Not connected**.
- **Demeanor Palette** and **Demeanor Emotion**: the palette playing, and the emotion it has drawn.
- **Demeanor Suspended**: the demeanor has stepped aside, for example while the character speaks.
- **Demeanor: Listening** and **Demeanor: Awaiting Response**: which of the two states the conversation reports.

## When should you look here?
- **A character never shows a demeanor**: check **Dialogue Source**. Not connected means nothing is telling it that someone is speaking to it.");


            Full(list, "demeanor.palette", "Demeanor Palette",
@"A short list of emotions the character drifts through. It picks one, plays it for a while as a whole emotion, then moves to another, with the weights deciding which come up most.

## Settings
- **Blend Mode**: how this palette meets the lingering mood. **Inherit** follows the listener's **Default Blend Mode**, **Replace** takes the face on its own, and **Additive** layers on top.
- **Fade In (s)** and **Fade Out (s)**: how the palette eases in when it starts and out when it stops.
- **Cycle Min (s)** and **Cycle Max (s)**: how long each emotion holds before the next.
- **Repeat Blend**: how the palette's emotion combines with another copy of itself, such as the same emotion drawn twice in a row. **Requested Max** carries the face across a redraw, **Contributed Max** lets it dip as one hands over to the next.

## Palette Emotions
Each entry is an emotion from the library, with an **Intensity** and a **Weight**. A higher weight gives that emotion more screen time.

## When should you touch this?
- **Most characters**: leave the shipped palette as it is.
- **The demeanor feels restless**: lengthen the cycle.
- **It feels static**: shorten it.
- **A character with a temperament of its own**: weight the emotions that suit it, and lower the intensities for a subtler face.

On the Emotion driver's idle palette, **Blend Mode** does nothing, since idle never competes for the face. See Demeanor Palettes in the documentation.");



            Full(list, "prosodydriver.references", "References",
@"The assets this driver reads.

## What is here
- **Prosody Rig Map**: which blendshapes the brows use, and what full emphasis looks like on them. Without one the brows stay still, and the head still moves.
- **Renderer Groups**: keeps this driver off a mesh another driver still uses.

## When should you touch this?
- **A new character**: let the **OneClick Wizard** fill these in.
- **The brows move wrongly, or not at all**: shape them in the **Face Rig Designer**'s Prosody channel.

See Setting It Up in the documentation.");

            Full(list, "prosodydriver.mode", "Mode",
@"How the voice moves the brows and the head. The brows lift on the moments being leant on, the head nods with the voice, and it drifts slowly side to side. Each of the three is switched on or off under **Settings**, in **Enable**.

## Drive Mode
- **Emphasis**: finds the emphasised syllables and gives each a brow lift and a head nod, with a pose of its own on questions and phrase endings. It needs the words, so it runs on baked lines only.
- **Signal**: follows the voice moment to moment. It reads **Live Signal** on live speech.
- **None**: leaves the brows and the head alone.

The driver keeps one choice for baked lines and one for live lines, and shows the one for the Speech driver's current mode. On live speech **Emphasis** is greyed.

## When should you touch this?
- **Most characters**: use **Emphasis** on baked lines and **Live Signal** on live ones.
- **A character that should answer the voice more loosely**: use **Signal** on baked lines too.

See Baked & Live in the documentation.");

            Full(list, "prosodydriver.settings", "Settings",
@"Which parts of the face the driver moves, and how the emphasis moves them.

## Enable
Switches each part on or off on its own.
- **Brow**: the brows lift with the voice.
- **Head Dip**: the head nods with the voice.
- **Head Turn**: the head drifts slowly side to side.

A part switched off is left alone, free for your own animation.

## Spring Feel
On **Emphasis**, **Brow** and **Head Dip** each have a **Spring Feel** toggle. Off, the part plays each emphasis as the same shaped rise and return, a clean, even beat. On, it follows that shape with a spring's give, softer and settling on its own, still in time with the voice. **Spring Speed** and **Spring Damping** set how closely it follows and how much it swings.

## When should you touch this?
- **Most characters**: leave it alone.
- **Your own animation drives the head or the brows**: switch that part off under **Enable**.
- **The beat should feel softer and more physical**: turn on that part's **Spring Feel**.");

            Full(list, "prosodydriver.setup", "Setup",
@"Which way the character stands and which way its head faces, so a nod dips straight down and a turn stays level.

## What is here
- **Character**, **Up Source**: where the character's vertical comes from. **Brain** shares the character's own up with every driver. **Custom** takes it from a transform you assign.
- **Head**, **Forward Source**: which way the head faces. **Eyes** borrows the frame the Eyes driver measured at setup. **Custom** is this driver's own captured frame. **Base Pose** works one out from the rig's pose at runtime.
- **Recapture Head Frame**: measures the head frame again and stores it under **Custom**.

A source with nothing stored falls through to the next one down, and a warning here says when it has.

## When should you touch this?
- **Most characters**: leave it alone. The OneClick Wizard sets it up.
- **The head nods at an angle**: set up the Eyes driver, or press **Recapture Head Frame**.
- **You re-parented the head bone or swapped the rig**: press **Recapture Head Frame**.

See The Head Nods at an Angle in the documentation.");

            Full(list, "prosodydriver.head_turn", "Head Turn",
@"The head's slow side-to-side drift through a line, the small turns a speaker makes without thinking. It eases off in the pauses and picks a fresh direction when the voice returns, the same in both drive modes.

**Horizontal Range (deg)** is how far the head drifts at most. A little keeps a character alive while it talks, and a lot reads as restless.

## When should you touch this?
- **Most characters**: leave it alone.
- **The head wanders too much**: lower **Horizontal Range (deg)**.
- **The head looks fixed in place while it talks**: raise it.
- **Your own animation turns the head**: switch **Head Turn** off under **Enable**.");

            Full(list, "prosodydriver.composition", "Composition",
@"How the brows and the head share the face with the other drivers.

## What is here
- **Prosody**, under **Region Profiles**: how much of the face this driver takes.

## When should you touch this?
- **Most characters**: leave it alone.

See The Resolver in the documentation.");

            Full(list, "prosodydriver.signal.brow", "Brow",
@"How the brows follow the voice moment to moment.

## Brow Drive Mode
- **Peak**: lifts the brows on the moments that stand out, and lets them settle between. **Emphasis Source** picks what stands out, **Pitch Accents** for the peaks in pitch or **Energy Accents** for the peaks in loudness.
- **Absolute Threshold**: raises the brows whenever the voice climbs above a level set for this character, for a steadier lift. **Auto-suggest…** works that level out from a sample clip.

**Brow Raise Amount** is how far the brows go on the strongest moment.

## When should you touch this?
- **The character looks startled**: lower **Brow Raise Amount** first.
- **The brows miss the moments that matter**: try the other **Emphasis Source**. Either can read better on a given voice.
- **Live speech**: use a loudness source, since pitch is not read live.

See How the Brows Follow the Voice in the documentation.");

            Full(list, "prosodydriver.signal.head_dip", "Head Dip",
@"How far the head nods with the loudness of the voice.

**Vertical Range (deg)** is how far the head dips at most. Small numbers go a long way, because the eye is sensitive to the head.

## When should you touch this?
- **Most characters**: leave it alone.
- **The head bobs too much**: lower **Vertical Range (deg)**.
- **The delivery looks stiff**: raise it a little.

On live lines, the Speech driver's **Amplitude Prosody** can scale the nod for live lines alone. See The Head in the documentation.");

            Full(list, "prosodydriver.emphasis.emphasis", "Emphasis",
@"How the driver decides which syllables carry the weight. It reads how each syllable was delivered against the rest of the same line, never against a fixed level, so a whisper and a shout each find their full range.

## Contrast
What a syllable has to stand out against to count as emphasised.
- **Contrast Scope**: the whole line, the syllables just around it, or both. The whole line follows the big shape of a performance, but a passage that stays loud all the way through can read flat against it. The neighbours catch the smaller stresses inside it.

## When should you touch this?
- **Most characters**: leave it alone.
- **A line looks underplayed, and its delivery changes a lot inside it**: set **Contrast Scope** to compare each syllable with the ones around it, or split the recording so each part is measured on its own.

See Where the Emphasis Comes From in the documentation.");

            Full(list, "prosodydriver.emphasis.brow", "Brow",
@"How the brows lift on the syllables that carry the weight, and where they rest between.

## Raise
**Max Raise** is how high the brows go on the most emphasised syllable, and every other lift is sized from it. It is the most visible control in the driver, and the easiest to overdo.

## Dip
**Rest Dip** sets how the brows sit around each lift.
- **Off**: they rest at neutral.
- **While Speaking**: they rest slightly below neutral while a line plays, so each lift stands out against a settled face, and ease back once it ends. **Rest Dip Amount** is how low.
- **Always**: the same low rest, kept between lines too.
- **Rebound**: they rest at neutral, and each lift is followed by a small dip below neutral before the brows settle. **Rebound Amount** is how deep, measured against the lift.

## When should you touch this?
- **Most characters**: leave it alone.
- **The character looks surprised**: lower **Max Raise**. A brow that moves on every accent reads as surprise, not emphasis.
- **The emphasis barely shows**: raise **Max Raise**.
- **The face looks heavy between emphases**: lower the amount, or set **Rest Dip** to **Off**.
- **The brows look like they bounce**: lower **Rebound Amount**.

See Tuning It in the documentation.");

            Full(list, "prosodydriver.emphasis.head_dip", "Head Dip",
@"How far the head nods on the syllables that carry the weight, the beat a speaker marks without meaning to.

**Max Vertical Dip (deg)** is how far the head dips on the most emphasised syllable, and every other nod is sized from it. Small numbers go a long way, because the head is large and the eye is sensitive to it.

## When should you touch this?
- **Most characters**: leave it alone.
- **The head bobs too much**: lower **Max Vertical Dip (deg)**.
- **The delivery looks stiff**: raise it a little.

See Tuning It in the documentation.");

            Full(list, "prosodydriver.emphasis.settle", "Head Dip Settle",
@"The head winding down toward the end of each phrase and holding still through the pause, the way a speaker settles between thoughts. A bigger break settles it further. Off, the nod runs straight through phrase ends. It needs the words, so it plays on baked lines only.

**Rest Target** is where the head waits while settled, from the pose the phrase left it in back to neutral.

## When should you touch this?
- **Most characters**: leave it alone.
- **The nod should run straight through phrase ends**: switch **Enable** off here.
- **The head should keep the attitude a phrase ended on**: move **Rest Target** away from neutral.

See Questions & Phrase Endings in the documentation.");

            Full(list, "prosodydriver.emphasis.question", "Question",
@"How the face asks along with the voice. A question does not end like a statement, and the face shows it. It needs the words, so it plays on baked lines only. Each part has its own **Enable**.

## Question Head Tilt & Lift
The head lifts and tilts a little at the end of a question, the look of someone waiting on an answer. **Vertical Chin Lift (deg)** and **Head Tilt (deg)** are how far. A small tilt reads as questioning, a large one as quizzical, and a less certain question gets a smaller pose.

## Polar Question Brow Raise
The brows raise on a yes or no question, joining the lift into one questioning look. **Raise** is how far. **Asymmetric** raises mostly one brow instead, a quizzical, characterful look rather than a plain question, and **Raised Side** and **Other Side** set how uneven it is. It needs separate left and right brow shapes on the rig.

## Wh-Question Brow Furrow
The brows gather on a question built on a question word, such as who, what or where. **Max** is how far. Keep it light, since a furrow easily reads as puzzled rather than asking. It needs a **Brow Furrow** blendshape in the prosody rig map, and a rig without one goes without.

## When should you touch this?
- **Most characters**: leave it alone.
- **A character who should not show its questions so plainly**: lower the amounts, or switch one part off.
- **A playful or quizzical character**: turn on **Asymmetric**.
- **Questions look puzzled rather than asking**: lower the furrow's **Max**.

See Questions & Phrase Endings in the documentation.");



            Full(list, "emotiondriver.references", "References",
@"The assets this driver reads. The rows follow the **Emotion Source** set under Mode.

## What is here
- **Layered Emotion Rig Map**, on Layered: the expressions on this rig, a brow raise, a squint, the corners of the mouth, that each emotion is built from.
- **Solid Emotion Rig Map**, on Solid: one recipe per emotion, on this rig's own emotion blendshapes.
- **Renderer Groups**: keeps this driver off a mesh another driver still uses.

## When should you touch this?
- **A new character**: let the **OneClick Wizard** fill these in.
- **An emotion looks wrong on this character**: reshape its expressions, or its recipe, in the **Face Rig Designer**, and watch it play in **Emotion Preview**.

See Layered & Solid in the documentation.");

            Full(list, "emotiondriver.mode", "Mode",
@"Whether this character shows emotion, and how emotion reaches its rig. Emotion is always authored, from a transcript tag, a Timeline track, your own code or a demeanor. Nothing here guesses a feeling from the voice.

## What is here
- **Emotion Enabled**: off runs the character with no emotion on the face at all. For a short pause, disable the component instead.
- **Emotion Source**: how each emotion is built. **Layered Emotions** builds it from expressions, each with its own weight and timing, the usual choice. **Solid Emotions** drives the rig's own emotion blendshapes directly, one recipe per emotion.

## When should you touch this?
- **Most characters**: use **Layered Emotions**.
- **Your rig ships good whole-emotion blendshapes**, an Angry of its own for example: try **Solid Emotions**. It needs a Solid Emotion Rig Map, which the OneClick Wizard makes when asked.

See Layered & Solid in the documentation.");

            Full(list, "emotiondriver.envelope", "Envelope",
@"How each emotion comes and goes: when its expressions arrive, how long they take, and the curve they travel. Every emotion ships with a rise and fall of its own, chosen for how that feeling moves.

## What is here
- **Arrival Order**: which expressions land first, and how far behind the rest follow.
- **Timing**: how long an emotion takes. **Default Ramp Up** and **Default Ramp Down** serve an emotion with no ramps of its own, such as Neutral, and **Minimum Hold** is the shortest time an emotion stays at full.
- **Curves**: the shape a rise and a fall travel.
- **Interruption**: what becomes of an emotion cut short. **Auto** lets FaceCue decide, **Custom** lets you.
- **Expression Blend**: how several expressions inside one emotion combine where they reach the same part of the face.
- **Emotion Blend**: how two different emotions combine where they reach the same part of the face.
- **Repeat Blend Within**: how two copies of one emotion combine when one line, clip or set asks for it again while it is still playing.
- **Repeat Blend Between**: how copies of one emotion combine when separate requests ask for it at once.
- **Mental State**: how the emotions playing count toward how worked up the character is, which quickens its blinking and widens its pupils. **Scale By Felt Strength** lets a faintly felt emotion count for less. The three blends answer the same questions the face's do, and each can follow the face or take a rule of its own.

## When should you touch this?
- **Most characters**: leave it alone.
- **A brief emotion is gone before it reads**: raise **Minimum Hold**, at the cost of a short moment running on past its words.
- **Two emotions held together leave the character calmer than they look**: set Mental State's **Emotion Blend** to **Additive**.
- **The eyes should react to a faint emotion as much as to a strong one**: switch **Scale By Felt Strength** off.

See Ramps in the documentation.");

            Full(list, "emotiondriver.residual_mood", "Residual Mood",
@"What an emotion leaves behind. When a line ends, a faint trace of its last emotion stays on the face, instead of snapping back to blank. A character who was angry a moment ago is not instantly neutral.

## What is here
- **Enable Residual Mood**: without it the face goes neutral the instant a line stops, which reads as the character switching off.
- **Fade In Time** and **Fade Out Time**: how the trace settles in and lets go.
- **Silence Timeout**, with **Hold Duration**: lets the trace fade on its own after holding a while with no new speech, so the idle demeanor can take over.
- **Variation**: a slow drift in strength, so the trace breathes instead of holding perfectly still.

## When should you touch this?
- **Most characters**: leave it alone.
- **The last mood lets go too soon in a long silence, or lingers too long**: change **Hold Duration**.
- **The mood should hold until the next line, however long the silence**: switch **Silence Timeout** off.
- **You want the last mood to settle into an idle one**: make sure **Silence Timeout** is on here, and and turn on **Enable Idle Demeanor**.

Greyed while **Emotion Enabled** is off. See Demeanor & Residual Mood in the documentation.");

            Full(list, "emotiondriver.idle_demeanor", "Idle Demeanor",
@"A calm, low-key mood the character drifts through while nothing else is driving the face, so it stays quietly alive between lines instead of dropping to a blank neutral.

## What is here
- **Enable Idle Demeanor**: turns the idle mood on.
- **Idle Demeanor Palette**: the emotions it drifts through, slower to cycle and quieter than the listening palettes, because it plays underneath everything else. The palette has help of its own.

It fades out the moment anything else takes the face.

## When should you touch this?
- **A character that should idle with a little life about it**: turn on **Enable Idle Demeanor**.
- **Residual Mood is on too**: make sure its **Silence Timeout** is on, so the last line's mood settles into this one.

Greyed while **Emotion Enabled** is off. See Demeanor Palettes in the documentation.");

            Full(list, "emotiondriver.output_smoothing", "Output Smoothing",
@"The last easing on the face before it is written, so an emotion's changes glide rather than step.

## What is here
- **Cue**: smoothing for every emotion that plays: a line's own emotion cues, an emotion track on the Timeline, an emotion played from your code, and every demeanor, the idle one and both listening ones alike.
- **Residual**: smoothing for the trace a line leaves behind, the **Residual Mood**. **Mood Change Blend** is how long that trace takes to cross from one feeling to the next when it changes.

## Rate Limiter or Smoother
Each has its own **Method**, and the two give the face a different feel.
- **Rate Limiter**: only steps in when the face changes faster than it allows, so an emotion arrives with the timing it was made with and only a sudden jump is softened.
- **Smoother**: eases every change toward where it is going, all the time. Emotions arrive rounder and softer, trailing a little behind.
- **Smoother Polish**, on **Rate Limiter**: lays a light touch of the Smoother over the limiter, rounding off its quickest moves.

## When should you touch this?
- **Most characters**: leave it alone.
- **Emotions look sluggish to arrive**: use less smoothing under **Cue**.
- **The lingering mood flickers**: use more smoothing under **Residual**.

Greyed while **Emotion Enabled** is off.");

            Full(list, "emotiondriver.composition", "Composition",
@"How emotion shares the face with the other drivers. On the mouth the words come first, and the emotion keeps a share.

## What is here
- **Emotion**, under **Region Profiles**: how much of each region an emotion takes.
- **Residual**: how much the lingering trace takes.

## When should you touch this?
- **Most characters**: leave it alone.
- **An emotion with a strong mouth crowds the words**: set **Lower Scope** on the FaceCue Resolver to **Per Region**.

See Emotion & Speech Share the Mouth in the documentation.");

            Full(list, "emotiondriver.optimization", "Optimization",
@"Settings that trade a little memory for less work during a performance, for projects that need every millisecond. Most characters never need them.

## What is here
- **Prepare Emotions**, under **Emotion Setup**: when the character gets its emotions ready to play.

## When should you touch this?
- **Most characters**: leave it alone.
- **Many characters start at once, each playing only a few emotions**: set **Prepare Emotions** to **On First Play**, so each one prepares only the emotions it plays.");

            Full(list, "emotiondriver.controls", "Controls",
@"Buttons for testing the driver in the editor.

## What is here
- **Clear Cache**: drops the emotion cues this character has loaded, so they are read again on the next line.

## When should you touch this?
- **You re-baked a clip with the scene open**: press **Clear Cache**.");

            Full(list, "emotiondriver.internal_status", "Internal Status",
@"Live readouts of what the driver is doing.

## Reading it
- **Active Clip ID**, **Is Playing** and **Has Cue Data**: the line playing, and whether its emotion cues loaded.
- **Strongest Emotion** and **Strongest Intensity**: what is on the face most right now.
- **Residual Emotion** and **Residual Intensity**: the trace the last line left.
- **Idle Demeanor Palette**, **Idle Emotion** and **Idle Fading**: what the idle demeanor is doing.
- **Emotion Layers**: every source reaching the face, and how much of each gets through.

## When should you look here?
- **An emotion you tagged never shows**: check **Has Cue Data**. False means the emotion cues for that clip were not found.
- **The face shows a mood you did not expect**: check **Emotion Layers** for what is contributing.");



            Full(list, "breathdriver.mode", "Mode",
@"The breath cycle, running on its own all the time and shaped by speech and exertion. A character who is not breathing reads as a prop, and almost nobody watching can say why.

## What it moves
- **The belly**: swells forward on each breath in. It carries the breath at rest.
- **The shoulders**: rise and fall a moment behind it.
- **The head**: a small nod in time, so a resting character never locks in place.
- **The chest**: joins in as the character works harder.

## When should you touch this?
- **Most characters**: use **Active**, and scope it down under **Setup** rather than turning it off.
- **A character seen from the shoulders up**: the shoulders and the head carry it, so switch off the parts below them.

See Breath in the documentation.");

            Full(list, "breathdriver.setup", "Setup",
@"Which bones each part of the breath moves. **Auto-Setup** finds them. Press it again after you re-parent bones or swap the rig's animator.

## Worth a look on your own character
FaceCue generally picks these bones for you, but every character is built a little differently, and one whose proportions are far from average may breathe a little differently than you expect. Along with the Eyes driver's **Auto-Setup**, this is the part of setup worth checking on your own rig.

## The parts
- **Head**, **Shoulders**, **Chest** and **Abdomen**: each has its own section and its own **Enable**.
- **Source**: where a part finds its bones. **Eyes** borrows what the Eyes driver found, **Animator** reads a humanoid rig, and **Custom** takes the bones you assign.
- **The peak settings**: how far each part moves on a full breath, such as the belly's **Peak Swell** and the shoulders' **Peak Elevation**.
- **Lag (ms)**: how far the shoulders or the head trail behind the breath.
- **Invert**: flips a part that moves the wrong way on this rig.
- **Stabilize Arms**, on the shoulders: the arm rides up with the shoulder while the hand stays put.

## Chest and Abdomen
Each needs at least two bones to move. Most rigs carry only one in the lower back, so the **OneClick Wizard** sets up the chest and leaves the **Abdomen** off.

For higher fidelity, give each a blendshape of its own: set **Mode** to **Blendshape** or **Both**, then pick the **Morph Renderer** and its **Morph Shape**. None of the supported rig families include one among their standard shapes. This pick is temporary: when breath gets its own channel and rig map, it moves there.

## When should you touch this?
- **A new character**: let the **OneClick Wizard** set it up, or press **Auto-Setup**, then watch a few breaths.
- **The breath moves the wrong part of the body**: check which bones each part found. On the **Eyes** source, the Eyes driver's **Auto-Setup** decides them.
- **The chest alone does not look right**: turn off **Enable Chest** and let the shoulders carry the breath, or set **Breath Mode** to **Disabled**.
- **A part moves the wrong way**: flip its **Invert**.
- **The breathing reads as heavy**: lower the belly's **Peak Swell** first. Real breathing at rest is barely visible.

A part whose source finds no bones says so here, and shows what it fell back to. See What It Moves in the documentation.");

            Full(list, "breathdriver.breathing", "Breathing",
@"The resting rhythm, and how it changes with what the character is doing.

## What is here
- **Cycle**: the shape of each breath. **Inhale Fraction** is how much of it is the breath in, and resting breathing is about half and half. **Organic Variation** varies the depth of each breath a little, so it never looks like a loop.
- **Per-State Settings**: how the rhythm changes while the character is idle, listening and speaking. It has help of its own.

## When should you touch this?
- **Most characters**: leave it alone.
- **The breathing looks mechanical**: check that **Organic Variation** is on.

See The Cycle in the documentation.");

            Full(list, "breathdriver.speech_mode", "Per-State Settings",
@"How the breath changes with the conversation. Speech rides on the exhale, since nobody can talk while breathing in, so the breath holds low through a line and a pause draws a refill.

## The tabs
- **While Idling**: the resting rhythm, set by **Idle Rate (bpm)**.
- **While Listening**: the rhythm while someone else speaks, set by **Listening Rate (bpm)**.
- **While Talking**: how the breath follows a line. **Hold Rate Scale** is how far the cycle eases down through it, **Silence Gap (s)** how long a pause must be before a refill, **Quick Inhale (s)** how fast that refill is, and **Anticipation (ms)** places a breath just before a scripted line.

## When should you touch this?
- **To give a character a temperament**: set its rates. Slower reads as calm, faster as agitated.
- **Refills land in every little gap**: lengthen **Silence Gap (s)**.
- **A line sounds like the speaker never runs out of air**: shorten it.

See While Speaking and Tuning It in the documentation.");

            Full(list, "breathdriver.heavier_breathing", "Heavier Breathing",
@"How the breath deepens and quickens as the character works harder. How hard it is working comes from your game, through the **Strain Source** world input on the Brain.

## What is here
Each part is its value at full strain, with a curve for how it gets there.
- **Rate** and **Depth**: faster, fuller breaths.
- **Inhale Sharpness**: a quicker, sharper breath in.
- **Shoulders Rising**, **Chest Heaving** and **Exhale Pull-In**: the upper body joining in.
- **Jitter**: extra unevenness under effort.

**Internal State** previews these at the character's current strain.

## When should you touch this?
- **Most characters**: leave it alone.
- **Effort looks theatrical**: lower **Depth** and **Shoulders Rising** first.

See Exertion in the documentation.");

            Full(list, "breathdriver.exhaustion_slump", "Exhaustion Slump",
@"A sustained slump as the character tires: it leans forward, the shoulders round, and the gaze holds. It adds visible motion, so it suits a character who should show fatigue in the body.

## What is here
- **Enable Slump**: switches it on.
- **Gaze Base**: the point the lean pivots from. Everything below it leans, and everything above re-aims to keep the eyes on their target.
- **Trunk Lean** and **Shoulder Round**: how far each goes at full strain, with a curve, and an **Invert Direction** for a rig where it runs the wrong way.
- **Timing**: how the slump comes and goes. **Ramp (s)** is how quickly it sets in, and **Decay (s)** how long it lingers once the effort stops.

## When should you touch this?
- **A character who should tire visibly**: turn on **Enable Slump**.
- **The lean runs backwards on this rig**: flip its **Invert Direction**.

See Exertion in the documentation.");

            Full(list, "breathdriver.internal_state", "Internal State",
@"Live readouts of what the breath is doing.

## Reading it
- **Eyes Driver** and **Humanoid Animator**: whether the sources the parts borrow bones from are present.
- **Chest**, **Abdomen** and **Clavicles**: which bones each part found, and through which source. **(fallback)** means the picked source found nothing.
- **Breath Value** and the peak angles: the breath as it plays.
- **Strain**: the heavier-breathing values at the character's current strain.

## When should you look here?
- **A part does not move**: check that it found its bones.
- **Tuning Heavier Breathing**: watch **Strain** while you shape the curves.");



            Full(list, "eyesdriver.references", "References",
@"The assets this driver reads.

## What is here
- **Eyes Rig Map**: the blendshapes the eyes use on this rig, the blinks, the lids, the squint and, on a blendshape rig, the look itself.
- **Character Up Reference**: which way is up for this character, for its turn limits. Point it elsewhere only when the character hangs under something that tilts the whole rig.
- **Renderer Groups**: keeps this driver off a mesh another driver still uses.

## When should you touch this?
- **A new character**: let the **OneClick Wizard** fill these in.
- **A blink or a lid looks wrong**: reshape it in the **Face Rig Designer**'s Eyes channel.

See Setup in the documentation.");

            Full(list, "eyesdriver.mode", "Mode",
@"Whether this driver moves the eyes at all. It owns more than the look: the blinks, the pupils, the small movements of a resting eye and the head's idle sway.

## What is here
- **Eyes Mode**: on or off. **Disabled** turns tracking off entirely and leaves any other eye system on the character to run on its own.
- **Release Debounce (s)**: how long a bone waits, once the look lets it go, before handing it back to the animation, so a momentary dip does not release it and grab it again.

## When should you touch this?
- **Most characters**: use **Active**.
- **A rig you drive some other way**: use **Disabled**.

See Setup in the documentation.");

            Full(list, "eyesdriver.setup", "Setup",
@"What the driver knows about the rig: which bones are the eyes, head, neck and body, which way each faces, and how far each can turn. **Auto-Setup** works it out, and the groups below it show what it decided.

## The groups
- **Eyes**: how the eyes move and where they rest, with help of its own. The cone limits say how far the eyes go. **Max** is as far as they can be pushed, **Command** as far as they choose to look, and **Comfort** where they settle on a long hold.
- **Head**: the head bone, which way it faces, how much of a turn it carries itself (**Chain Share**) and how far it can go.
- **Neck** and **Body**: the rest of the chain. **Trunk Split** divides a body turn between chest and abdomen, and greys when every body bone is marked Chest.

## When should you touch this?
- **A rig set up cleanly**: leave it alone.
- **The character looks somewhere wrong by a fixed amount**: find which bone's frame is off, and correct it here.
- **A body animated by hand that must stay exact**: empty the **Body Bone Chain**, and the body never turns.

A limit set out of order, or a bone frame that looks wrong, is flagged here. See Bones & Blendshapes and The Rest of Setup in the documentation.");

            Full(list, "eyesdriver.setup.eyes", "Eyes",
@"How the eyeballs are moved, which way each one faces, and where they rest when nothing is asked of them.

## Bone or Blendshape
**Eye Gaze** picks how the eyes move, and setup picks it for you from whether the rig has eye bones.
- **Bone**: turns the eye bones. Each eye aims on its own, so the two can turn in slightly toward something close. The usual choice for a rig with eye bones.
- **Blendshape**: drives the rig's gaze blendshapes instead, for a rig with no eye bones. The two eyes move as one.

On **Blendshape**, **Hold Eye Bones At Rest** keeps an animation's eye movement from showing through the shapes, on a rig that has eye bones as well.

## Each Eye
On **Bone**, **Left Eye** and **Right Eye** show the bone each eye turns, the way it faces and which way is up on it, as setup measured them. A wrong up shows as lids moving against the eyes.

## Resting State
Real eyes rest a little downcast rather than dead level, and up close the difference shows. **Lowered** lets the eyes settle slightly below head level when nothing asks otherwise, and **Angle (°)** is how far. Off, the resting gaze stays level.

## When should you touch this?
- **Most characters**: leave it alone.
- **A rig with eye bones that reads better on its shapes**: switch **Eye Gaze** to **Blendshape**.
- **The character looks drowsy at rest**: lower **Angle (°)**, or switch **Lowered** off.

See Bones & Blendshapes in the documentation.");

            Full(list, "eyesdriver.auto_setup", "Auto-Setup",
@"The chain below the head, worked out from the rig in one go.

## Worth a look on your own character
FaceCue generally picks these bones for you. Every character is built a little differently, though, and one whose proportions are far from average may turn or breathe a little differently than you expect. So of everything in setup, this is the part worth checking on your own rig, along with the bones the breath uses on the Breath driver's **Setup**.

The count that matters most is **Waist Bone Count**, how many spine bones between the chest and the hips count as the lower back. With some, a torso turn is shared between the chest and the lower back, the way a real body twists. At zero the whole turn rides the chest. It also decides whether the breath can move the belly, which needs at least two.

## What is here
- **Neck Bone Count** and **Chest Bone Count**: the rest of the chain, counted down the spine from the head.
- **Auto Setup**: runs every step. The **Steps** menu beside it runs them one at a time. They are **Detect Head**, **Detect Eyes**, **Populate from Head**, which fills the neck and body lists, and **Detect Which Way The Bones Face**.
- **Chain Preset**: how a turn is shared between the head and the neck. **Natural** suits people, **Head Heavy** a crisp head-point, **Body Heavy** a heavier, steadier head. The body's own range follows the human spine whichever you pick.
- The turn and nod ranges: how far the whole neck can go. A range past what people can do is flagged, and is fine for a creature.

## When should you touch this?
- **A new character**: let the **OneClick Wizard** set the counts and run this for you, then watch a turn and a breath.
- **The body bends in the wrong place on a turn**: adjust **Chest Bone Count** and **Waist Bone Count**, then press **Auto Setup**.
- **The breath moves the wrong part of the body**: check which bones each part found, on the Breath driver's **Setup**.
- **A rig the wizard does not know**: set the three counts to what the rig has, then press **Auto Setup**.
- **You changed the rig**: run **Auto Setup** again. **Populate from Head** overwrites the lists.
- **The body should stay still**: fill the trunk anyway, and keep it out of looks under **Posture & Trunk**. Biomechanical reads the trunk to know which way the character faces.

Where several bones match an eye about equally, the setup stops and asks, one eye at a time. See Auto-Setup in the documentation.");

            Full(list, "eyesdriver.gaze_delivery", "Gaze Delivery",
@"The choices about how this character looks, as against how an engine carries a look out. Pace Relaxation works under both engines, Look Balance, When It Tires and Settling under Biomechanical.

## Pace Relaxation
How calmly the character turns its head into a look. Raise it and the head eases into the turn and reaches a lower top speed, and the look still lands where it would have.

People turn their heads at very different speeds when they set out to, yet in everyday looking their pace barely changes. The lower half of the range covers that everyday band, from brisk to relaxed. Past the middle the inspector marks the pace as deliberate, slower than people turn in everyday looking.

## Look Balance
How a look is shared between the eyes and the rest of the character. The middle is the character's ordinary look. Lower it and the eyes take more while the head holds back, a sidelong look that does not turn to what it watches. Raise it and the head and body take more, so the character turns to face what it looks at, and leans in on a look down. Every position still lands the look on its target.

People shift this balance with what a look is for. Told to keep their heads still, they look with their eyes almost alone. Expecting to keep looking at something, they bring the head in sooner. Working at something, they turn the body toward it.

## When It Tires
A balanced look can strain the character more than an ordinary one, with the eyes held far over in a sidelong look. **Body Wins** lets that strain tire the look like any other, and as the character eases off, its ordinary look takes over again: a long sidelong look turns the head round in the end. **Balance Holds** keeps the look as it is for as long as it lasts.

## Settling
How the head finishes a look once the eyes have landed on it. **Straight In** brings the head round in one move. **Land Short & Settle** stops the head short, then brings it round after **Settle Delay (s)** and over **Settle Time (s)**. **Land Short & Stay** leaves the head where the look landed, and the eyes keep the rest.

It shows on looks to the side. Settling is what the head does after a look arrives, where Look Balance shares the whole look between the eyes and the head, so the more Look Balance leaves to the eyes, the less there is for the head to come round to.

## For One Look
A single look can set its own pace, balance and settling, from code or from a gaze clip on a Timeline. That is how a calm character still turns sharply to a slammed door, a brisk one turns slowly to face someone it has chosen to look at, a guard keeps an eye on a prisoner without turning its head, and a glance at a noise becomes a turn of the head a moment later.

## When should you touch this?
- **Most characters**: leave it alone.
- **A calm, unhurried character**: raise **Pace Relaxation**, staying in the lower half.
- **A character taking its time on purpose**: take it past the middle.
- **A character that watches from the corner of its eye**: lower **Look Balance**.
- **A character that turns to face whatever it looks at**: raise **Look Balance**.
- **A character whose eyes should stay on a look after it lands**: set **Settling** to **Land Short & Stay**.

See Gaze Delivery in the documentation.");

            Full(list, "eyesdriver.behavior", "Behavior",
@"The choices about how the eyes look that belong to neither engine.

## What is here
- **Conversant State**: whether the eyes work out for themselves that the character is talking, listening or idle. **Auto** takes it from the character, and the fixed modes pin it for testing.
- **Eye Convergence**: how the two eyes aim together. **Converge** points each at the target on its own, so they cross slightly on something close. **Parallel** turns both as one, a cleaner, stylised look. On a **Blendshape** rig the eyes move as one, so it stays on Parallel.
- **Engagement Timing**: how quickly each part takes up a look and lets it go.

## When should you touch this?
- **Most characters**: leave it alone.
- **A rig whose eyes were built to move as a pair**: use **Parallel**.

See Behavior in the documentation.");

            Full(list, "eyesdriver.engine", "Engine",
@"How the chain turns toward a target. Two engines, offered side by side.

## Engine
- **Biomechanical**: a simulation of how a head and a pair of eyes actually move, built from the measured physiology. For characters people will look at up close.
- **Simple**: points the chain straight at the target, the familiar game-character look, at a lower cost. For a crowd.

The sections for each engine appear only while it is selected, so flipping the row is also how you inspect the other.

## On Simple
**Eye Effort (%)**, **Neck Effort (%)**, **Chest Effort (%)** and **Abdomen Effort (%)** are how much of each part's range a look may spend before the rest passes further down the chain. Lower **Eye Effort (%)** and the eyes stop nearer their comfortable range, so the head takes over sooner.

## On Biomechanical
- **Physiology**: the character's built-in traits, such as how far its peripheral vision reaches.
- **Responses**, **The Gaze** and **Posture & Trunk**: each has help of its own.

## When should you touch this?
- **The character people look at**: use **Biomechanical**.
- **A crowd**: use **Simple**. For one character the saving is modest, and the output rate is the better lever.

A character can switch engines from code, keeping its look across the switch. See Two Engines in the documentation.");

            Full(list, "eyesdriver.responses", "Responses",
@"How the character reads a target and how its body carries the look out, in the order a look happens. Biomechanical only.

## What is here
- **What Counts As Deliberate**: whether body movement is something the character is doing or something being done to it. The other three read this rather than set it.
- **Cognitive Response**: what the character works out, where the target is, whether it is moving, and whether the look is done yet. **Tracking Fidelity (%)** is how faithfully it follows, and **Unseen Persistence (s)** how long it keeps following something it cannot see.
- **Physical Response**: how the body carries the look out, the shape of each movement, what it does when something disrupts a look, and the weight of the head.
- **Reflex Response**: what keeps everything steady while that happens, the eyes on the target while the head is still turning, and the head steady in space.

## When should you touch this?
- **Most characters**: leave it alone. These change a character's temperament, not whether the engine works.
- **A snappier or a more deliberate character**: start with **Movement Shape**, under Physical Response.

See Built From the Research in the documentation.");

            Full(list, "eyesdriver.the_gaze", "The Gaze",
@"How the eyes and head share a look. The eyes take it first, and the head joins only once they would have to reach further than is comfortable, so a glance and a full turn come from the same rule. Biomechanical only.

## What is here
- **Starting The Gaze**: how far the eyes go before the head joins, up, down and sideways, set by **Head Joins At**.
- **Holding The Gaze**: how a look carries on once it lands. **Head Finish Time (s)** is how quickly the head arrives. How the head finishes a look, **Settling**, is in Gaze Delivery.
- **Retreat To Comfort**: what becomes of a look the character cannot comfortably keep, set by **Comfort Limit**. **Retreat** holds, tires and eases off the way people do, over the **Endure** times. **No Comfort Limit** never tires. **Limit Inside Comfort** never leaves its comfortable range, and never tires.
- **Beyond Reach**: what the character does about a target it cannot reach. **Out Of Reach** picks **Reach & Request**, or **Eyes Only** for a character that will not crane. **Request A Body Turn** tells your game when the body needs to turn, and **Seeing** is whether the character judges its own line of sight.
- **Returning The Gaze**: how the head comes home when the look ends.

## When should you touch this?
- **A character that should never tire**: use **No Comfort Limit**.
- **Your game should turn the body toward a target out of reach**: turn on **Request A Body Turn** and handle the **BodyReorientRequested** event.

See How the Eyes and Head Share a Look, and Comfort & Reach, in the documentation.");

            Full(list, "eyesdriver.posture_trunk", "Posture & Trunk",
@"The trunk's own choices: how the character is sitting or standing, and how far it leans. Biomechanical only.

## What is here
- **Posture**: how the character is placed, **Standing**, **Seated · Fixed Chair** or **Seated · Swivel Chair**. It sets how much the body can help with a look, and your code can change it as the character sits and stands.
- **Involvement**: every way the body joins in. **Trunk At Settle** lets it in on a look too big for the head and eyes to hold comfortably, and **Trunk At Lean Back** when something comes too close, the same switch the Features section carries.
- **Lean Delivery** and **Lean Conduct**: how the lean arrives, what it does between looks, and what it does when a look is given up.

## When should you touch this?
- **A seated character**: set its **Posture**.
- **A body that should never move with a look**: turn off both switches under **Involvement**.

See The Trunk in the documentation.");

            Full(list, "eyesdriver.microsaccades", "Microsaccades",
@"The tiny corrections an eye makes while holding a target, far smaller than the ones that scan a room. They are how an eye holds a target instead of locking onto it. Without them a held gaze freezes, one of the things that reads as a doll rather than a person.

## When should you touch this?
- **A character seen close up**: use them. They matter most there, and earn their cost in VR.
- **A character only ever seen from a distance**: switch off **Enable**, since nobody can see them.

Runs under either engine. See Microsaccades in the documentation.");

            Full(list, "eyesdriver.ocular_drift", "Ocular Drift",
@"The slow wander a held gaze has. A real eye never holds perfectly still. It meanders around whatever it is looking at, and the microsaccades pull it back. Without it the eye sits dead still between those corrections, and that stillness reads as lifeless however small they are.

## When should you touch this?
- **Most characters**: leave it alone.
- **The eyes look restless**: lower **Wander (deg)**.

Runs under either engine. See Ocular Drift in the documentation.");

            Full(list, "eyesdriver.prosody_attenuator", "Prosody Attenuator",
@"Eases off the head's speaking motion while the head turns to a new look, so the lively nods of talking and the deliberate turn do not fight each other.

## When should you touch this?
- **Most characters**: leave it alone.
- **The head looks unsteady when a talking character turns to look**: check that **Enable** is on.

Runs under either engine.");

            Full(list, "eyesdriver.leveling", "Head Leveling",
@"The head righting itself against the body. A real head stays near upright as the body leans, where a head fixed to the spine would tip with every lean.

## While Looking
On Simple, **Leveling** keeps the head level while the character looks at something. On Biomechanical the engine levels the head itself while it looks, so there is nothing to set.

## While At Rest
**Leveling** switches it on or off while the character has nothing to look at, and the rows under it shape how the head levels. On Simple with leveling on while looking, they shape that too.
- **Column Gain (%)**: how much of the body's lean the head undoes. A real head undoes most of it.
- **Hold True Vertical (%)**: how much the head stays plumb when the body leans in on purpose. Low, it settles into that lean with the body. High, it holds steadily upright, a composed, alert character.
- **Lean With The Body**: settles onto a lean the body took on purpose instead of fighting back to upright.
- **Gaze-Up Bias (°)**: tilts where level sits, for a slightly lifted carriage.

## When should you touch this?
- **Most characters**: leave it alone.
- **A character whose animation leans on purpose**: switch **Leveling** off at rest, so the head follows the animation.
- **A guard, a soldier, anyone who keeps their head level even as they lean in**: raise **Hold True Vertical (%)**.
- **A loose, slouching character**: lower **Column Gain (%)**.

See Head Leveling in the documentation.");

            Full(list, "eyesdriver.saccade_states", "Per-State Settings",
@"The same settings kept three times over, because a talker, a listener and someone with nothing to do look around the room differently. The character uses the set for whatever it is doing, which it works out for itself unless **Conversant State** under **Behavior** pins it.

## The tabs
- **While Idling**: nothing to attend to, so the eyes roam the most.
- **While Talking**: a speaker breaks away from a face often, to think and to hold the floor.
- **While Listening**: a listener stays on the speaker's face far more, one of the clearest differences between the two.

## In each
- **Magnitude (°)**: how far the eyes dart from whatever they are looking at.
- **Snappy Envelope** and **Lazy Envelope**: the quick end and the slow end of one range, not two settings that take turns. Every dart is timed somewhere between them, so no two are alike, and its rise and its hold come from the same point in the range, which keeps a quick dart from lingering like a slow one.

## When should you touch this?
- **Most characters**: leave it alone.
- **A character who should read as more attentive**: make the darts smaller while listening.
- **A restless or nervous character**: make them larger while idling.

See The Eyes at Rest in the documentation.");

            Full(list, "eyesdriver.scanning_saccades", "Scanning Saccades",
@"The larger movements that break away to something else worth looking at and come back, moving only the eyes while the head and body stay put. They keep going even with nothing to look at.

## What is here
- **Per-State Settings**: how often and how far, on a tab each for **While Idling**, **While Talking** and **While Listening**. A talker breaks away from a face noticeably more often than a listener, one of the clearest differences between the two.
- **Vertical Bias (%)** and **Min Interval (s)**: where they tend to land, and the shortest gap between them.

## When should you touch this?
- **Most characters**: leave it alone.
- **A character who should seem more attentive**: lower the rate while **Listening**.

See Scanning Saccades in the documentation.");

            Full(list, "eyesdriver.close_range", "On Target Too Close",
@"What the character does when something comes too close to the face.

## What is here
- **Minimum Tracking Distance (m)**: inside this, the eyes stop aiming straight at the target, so they do not cross and flicker. The character still has the target, it just stops chasing it.
- **Too Close To Track**: what the head does then, keep facing whoever stepped in close and let only the eyes go, or let go of the whole look.
- **Lean Back The Trunk**: something closer than the character's **Hard Personal Space (m)**, in front of the face, eases it back just far enough to keep that distance, and **Soft Personal Space (m)** draws a slow drift back further out, with the head dipping a little while the eyes keep tracking. **Lean (°)** is how far it can go, and **Hunch (°)** how far the chest rounds forward to keep facing the thing.
- **Protective Blink**: something coming at the face fast draws one blink, just before it would arrive. Something that comes close slowly draws none, and the eyes stay open to keep watching it.

## When should you touch this?
- **VR, or any character a player can walk up to**: turn on **Lean Back The Trunk**, so a player who steps in too close gets the room a person would give.
- **A character who should stand its ground**: switch it off.
- **A character who should not flinch**: switch off **Blink At Fast Approach**.

A body with no backward comfort has nothing to lean back with, and says so here. See Too Close in the documentation.");

            Full(list, "eyesdriver.idle_head_sway", "Idle Head Sway",
@"The head at rest is never still. This is its motion, with a master **Enable** and its pieces inside.

## What is here
- **Constant Drift**: the fine, restless drift across nod, turn and tilt, with a slow pull back toward neutral.
- **Postural Shifts**: the occasional re-settle to a new resting angle, the head and neck moving as one while the eyes hold their target.
- **Tuning**: how much of the sway runs while talking, idle, listening and tracking.

## When should you touch this?
- **Most characters**: leave it alone.
- **A restless or a composed character**: raise or lower the **Constant Drift** amounts.

See Idle Head Motion in the documentation.");

            Full(list, "eyesdriver.listening_gestures", "Listening Gestures",
@"The small nods a listener gives while somebody else is talking. A character that holds perfectly still while being spoken to reads as absent, even when its eyes are alive.

A nod is rarely a single dip. Some arrive in short runs that narrow as they go, and a run leaves the head sitting slightly lower than it started, which it then drifts back up from.

This is what a nod **looks like**. Deciding **when** one happens is on the listener side of the character, next to the demeanor palettes, under **Nodding**, and these same rows show there as well. **Nod Shape** is in use either way, because a nod your own code asks for is built from it too. **Underlying Sway** only matters while the character nods on its own, so it greys out while **Nodding** is **None**.

## What is here
- **Nod Shape ▸ Nod Depth (°)** and **Nod Duration (ms)**: how far the head dips, and how long one dip and return takes.
- **Nod Shape ▸ Nod-to-Nod Variation**: shallower nods, runs of two or three, and how far the head settles by the end of a run.
- **Underlying Sway ▸ Sway Adjustment** and **Idle Head Sway (×)**: how much of the head's idle drift runs underneath. The nods need something to sit on, and this is the same figure as **While Listening** under Idle Head Sway, either scaling it or standing in for it.

## When should you touch this?
- **The nods read as agreement rather than attention**: lower **Nod Depth (°)**.
- **A character whose head sits small in frame**: raise **Nod Depth (°)** so the movement carries.
- **A character goes rigid between nods**: raise **Underlying Sway ▸ Idle Head Sway (×)**. Nods need something underneath them.

See Listening Gestures in the documentation.");

            Full(list, "eyesdriver.look_aways", "Look-Aways",
@"A character glancing away from whoever it is talking to, the way a person does while searching for a word, and looking back once it has it.

A look-away never lets go of what the character is looking at. The eyes leave and come back, the head turns a little with them, more on a big look, and the body stays where it is.

## Thinking
A Thinking look-away plays where the dialogue marks the character as thinking, where a Thinking clip on the Timeline does, or when your own code asks for one. Nothing is detected on its own. Mark a single moment for a short look-away, or a whole phrase for one that fills it:

```
I've been applying to <Thinking/> two jobs a day.
I've been applying to <Thinking>probably two jobs a day</Thinking>.
```

## What is here
- **Thinking ▸ Enable**: whether this character looks away while thinking, wherever the thinking comes from.
- **Shape ▸ Vertical Size (°)**, **Moment Length (s)** and **Head Share (%)**: how far the eyes go, how long a marked moment's look-away lasts, and how much the head joins in. Each look-away picks its own from the ranges.
- **Shape**, the deeper rows: how often a look goes up or to one side, which side, how far the eyes go before the head takes over, and how quickly the eyes leave and come back.

## When should you touch this?
- **The look-aways read as too big or too busy**: lower **Vertical Size (°)**.
- **The head looks frozen while the eyes move**: raise **Head Share (%)**.
- **A character who should hold the listener's eye while thinking**: switch **Enable** off.

See Looking Away in the documentation.");

            Full(list, "eyesdriver.output_conditioning", "Output Conditioning",
@"The last smoothing on the look, and a cap on how fast it can move, so a look reads clean instead of stepping or snapping.

## What is here
- **Enable**: off shows the raw motion straight from the engine, which can look jittery. It is a diagnostic.
- **Smoother**: how the motion is smoothed. **Adaptive** smooths hard while a part is nearly still, to settle a held pose, and eases off as it speeds up so quick looks stay crisp. **Fixed** is a steady amount, and on Simple **Zones** sets it per part or as one **Uniform** time.
- **Rate Limiter**: caps how fast each part can turn, so a look never whips faster than a person could. It only steps in on sudden jumps, like a target that teleports.

## When should you touch this?
- **Most characters**: leave it alone.
- **The look steps or jitters**: check that **Enable** is on.

See Output Conditioning in the documentation.");

            Full(list, "eyesdriver.blink", "Blink",
@"Blinks keep their own schedule, so two characters never blink in unison, and the rate follows what the character is doing.

## What is here
- **Typical Gap (s)** and **Blink Duration (ms)**: the resting rhythm, and how long each blink takes.
- **Blink-to-Blink Variation**: each blink closes its own amount and moves a little differently, so no two are alike.
- **Lid Closure**: how far the lids go, and the rare blink that closes past it into a squeeze.
- **Lid Tightening & Cheek**: the small movement of the skin around the eye and, on the hardest blinks, the cheek.
- **Speaking Blinks**: talking raises the rate, and on a baked line blinks can fall with the phrasing.
- **Thinking Blinks**: thinking lowers it, but only on moments marked as thinking in the dialogue. Nothing is detected on its own.
- **Worked-Up Blinks**: raises the rate as the character gets worked up, which is the agitation and excitement its emotions carry. A moment marked in the dialogue can raise it too.
- **Gaze-Shift Blinks**: a chance of a blink on a big look.

Listening changes nothing, on purpose, because paying attention does not change how often people blink.

## When should you touch this?
- **Most characters**: leave it alone.
- **A character who should seem calmer or tenser**: lengthen or shorten the **Typical Gap (s)**.

See Blinks & Lids in the documentation.");

            Full(list, "eyesdriver.squint", "Squint",
@"The eyes narrowing, for four reasons, a group each.

## What is here
- **Focus Squint**: narrowing on something very close. **Minimum Focus Distance (m)** is where it starts.
- **Light Reflex**: narrowing as the light rises, easing as the character gets used to it. It rides the pupils' light reflex, so it does nothing while that is off.
- **Glare Reflex**: narrowing that holds for as long as the light stays past **Glare Brightness Threshold**.
- **Strain Squint**: narrowing as the eyes strain, from the Brain's **Strain Source**.

Each group carries its own strength, so one reason can narrow the eyes further than another.

## When should you touch this?
- **Most characters**: leave it alone.
- **The eyes narrow too readily on close objects**: lower **Minimum Focus Distance (m)**.
- **One of the three narrows the eyes too far**: lower that group's **Squint Strength**.

See Strain in the documentation.");

            Full(list, "eyesdriver.pupil", "Pupil",
@"The pupils respond to four things, a group each. A character both worked up and thinking hard has wider eyes than either would give alone.

## What is here
- **Arousal Dilation**: how worked up the character is widens them, rising and settling gradually. It comes from the character's Mental State.
- **Cognitive Dilation**: thinking hard widens them too, on moments marked as thinking.
- **Light Reflex**: they rest small in bright places and wide in dim ones, and flinch narrower when the light suddenly jumps up. The reading comes from the Brain's **Light Source** world input.
- **Pupil Unrest**: a little movement, so they never sit perfectly still.

## When should you touch this?
- **Most characters**: leave it alone.
- **A scene with changing light**: give the character a **Light Source**, or the pupils keep the light they started in.

See Pupils in the documentation.");

            Full(list, "eyesdriver.gaze_lids", "Gaze Lids",
@"The lids, brows and eye contour following the eyes, on top of the eyeball turning. Look sharply up or down and the lid trails a moment behind. Look far to the side and the lids narrow with it. Without this, a face looks wrong in a way nobody can quite name.

## What is here
- **Enable**: off leaves only the eyeball moving, a handy way to isolate a problem with these shapes.
- **Horizontal** and **Vertical**: whether the lids follow side-to-side and up-and-down looks, and for up and down, which way the rig's shapes run and how far they reach.
- **Lag**: how quickly the lid catches up with an upward or downward look.

## When should you touch this?
- **Most characters**: leave it alone.
- **The lids move the wrong way up and down on this rig**: check **Up/Down Convention**.
- **The eye contour sits slightly off with the eyes facing front**: trim it with **Vertical Offset (%)**.

See Blinks & Lids in the documentation.");

            Full(list, "eyesdriver.composition", "Composition",
@"How the eyes' parts share the face with the other drivers.

## What is here
- **Lids**, **Squint**, **Pupil** and **Brow**, under **Region Profiles**: how much of each region those parts take.

## When should you touch this?
- **Most characters**: leave it alone.

See The Resolver in the documentation.");

            Full(list, "eyesdriver.diagnostics", "Diagnostics",
@"Tools for checking the driver in the editor.

## What is here
- **Verify Bindings**: writes to the Console how many blendshapes each eye recipe finds on this character, and warns about any that find none.
- **Test Blink**: fires a blink now.
- **Idle Head Sway**: when the next postural shift is due, and a button to fire one now.

## When should you touch this?
- **A blink or a lid does nothing**: press **Verify Bindings**.");

            Full(list, "eyesdriver.gizmos", "Gizmos",
@"What the driver draws in the Scene view.

## What is here
- **Visibility**: labels, the neck and body bones, and the eye cones.
- **Aim Lines**: where the eyes actually aim, in yellow, and where they are asked to aim, in cyan.
- **Sizing** and **Colors**: how big the lines are, and their colours per engine.

## When should you touch this?
- **A look lands in the wrong place**: compare the actual and the desired aim lines.");

            Full(list, "eyesdriver.internal_state", "Internal State",
@"Live readouts of what the driver is doing.

## Reading it
- **Tick**: whether anything is running the driver at all.
- **Blink** and **Pupil & Lids**: the blink schedule, and the pupil and lid state.
- **Saccades & Drift** and **Idle Head Sway**: the small movements of a resting eye and head.
- **Gaze & Head Aim**: where the eyes and head are aiming.
- **Landing The Gaze** and **Retreat To Comfort**: where the head is aiming, how far it has got, and where it sits against its comfortable range.

## When should you look here?
- **Nothing moves**: check **Tick**. A count that never rises means nothing is running the driver.
- **A look behaves oddly**: read where the head is aiming and how far it has got.
- **Tuning the sway or the blinks**: watch them here while you change them.");



            Full(list, "resolver.composition", "Composition",
@"How every driver's work becomes one face. Each driver says what it wants the face to do, and the resolver decides how much of each shows, region by region. On the mouth the words come first, and an emotion keeps what speech is not using.

## When should you touch this?
- **Most characters**: leave it alone.
- **An emotion with a strong mouth crowds the words**: set **Lower Scope**, under **Blend Usage**, to **Per Region**. The emotion then eases back across the whole mouth while the character speaks.

See Emotion and Speech on the Mouth in the documentation.");

            Full(list, "resolver.ik_compensation", "IK Compensation",
@"A look that turns the head and chest turns the shoulders with them, and the arm carries a placed hand off its mark. A hand resting on a table slides across it, and a hand holding a prop moves the prop. This puts the hand back where the animation left it. It undoes only FaceCue's own pull, from the look, the breath and the small sway, so a hand the animation moves is still followed.

It is experimental. It has had less testing than the rest of FaceCue, so check what it does to a hand on your own rig before relying on it in a scene.

## Setting it up
- **Mode**: use **Enabled**. Nothing is held while it is **Disabled**.
- **Setup**: fill in the arms, then raise each hand's **Weight**. A hand at zero is not held, and this is the step that is easy to miss.
- **Status**, under **Internal State**: says how many hands are held once it is working.

## When should you touch this?
- **A character whose hands rest on something or hold a prop while it looks around**: turn it on.
- **A hand another IK system already holds**: leave that hand to it, by switching off the hand's **Enabled**.
- **Nothing seems to happen**: check **Status**. When it reads **Idle**, no hand has a **Weight** above zero, or no arm is filled in.

See IK Compensation in the documentation.");

            Full(list, "resolver.ik_setup", "Setup",
@"Which hands are held, and the arm above each one.

## What is here
- **Source**: how the arms are filled in. **Humanoid** reads both from the character's humanoid avatar. **Manual** is for a rig without one: assign each hand, then fill its arm.
- **Auto Setup**: fills the arms. The **Hands** menu beside it fills one side.
- **Left Hand** and **Right Hand**: one hand each. **Weight** is how firmly it is held, from zero to one. **Pin Rotation** keeps the angle the animation gave the hand as well as its place, which matters wherever the hand grips something.
- **Chain Joints**: the bones allowed to bend to put that hand back, shoulder down to wrist. **Fill Chain From Hand** works them out for you.

## Additional Effectors
Anything else on the character that should stay where the animation put it, held exactly the way a hand is. It is not limited to hands, and there is no fixed number of them.

Each one is three things: the **Effector**, the transform that must stay put, its **Chain Joints**, the bones above it that may bend to keep it there, and its **Weight**, how firmly.

**What the hand groups do not already cover.** A hand group holds the hand and nothing else. Every joint above it, the elbow included, is what bends to keep that hand in place, so an arm already set up protects one point on it: the hand. Anything else that touches the world needs saying.

**A worked example.** A character rests both forearms on a table, hands open and free, and looks across the room. The look turns the chest, the chest carries the shoulders, and the forearms slide across the table while the hands, held by nothing, go with them. Press **Add Effector**, assign a forearm as the **Effector**, press **Fill Chain From Hand** to work out the bones above it, raise **Weight** to one, and turn on **Pin Rotation** so the forearm keeps its angle on the surface as well as its place. Repeat for the other side and leave both hand groups off, since the hands are not the part touching anything.

Other things worth an effector: a limb the hand groups cannot describe, such as a creature's foreleg or a braced wing, and on a rig whose body bones reach the hips, a foot planted on a rung or a step.

⚠ Hold one point per limb. Pinning a hand and its own forearm sets two holds against the same bones.

## When should you touch this?
- **A new character**: press **Auto Setup**. The brain's **Auto Setup Character** runs it too.
- **A hand should be held**: raise its **Weight**.
- **A hand should only be held some of the time**: set its weight from your own script at those moments, and ramp it so the hand lets go smoothly.
- **Something other than a hand slides when the character looks around**: give it an effector of its own. A hand group holds the hand alone, whatever else is on that arm.
- **A group warns that a joint is a bone the gaze turns**: press **Fill Chain From Hand**. The chain has to start below the bones the look turns, or it would be undoing the look itself.

A hand whose arm is not filled in says so in its group. See Setting It Up in the documentation.");

            Full(list, "resolver.ik_solver_settings", "Solver Settings",
@"Putting a hand back where the animation left it means bending the arm above it, and an arm can reach the same spot in more than one way. These settings choose which way, and say what happens when the spot is further than the arm can go.

## Solver Mode
How the arm bends to reach.

- **Adaptive**: bends at the elbow for a spot the arm can fold to, and spreads the reach along the whole arm as the spot gets further away, crossfading between the two. It is what a real arm looks like doing this, and it is the one to stay on.
- **Swivel**: always bends at the elbow, keeping the elbow angle the animation gave it and leaving the collarbone alone. Predictable, and the one to pick when the shoulder must not move at all.
- **FABRIK**: always spreads the correction along the whole arm. Every joint gives a little, which reaches further but lets the shoulder drift.

## Swivel Reference
An elbow can sit anywhere on a circle while the hand stays put, so something has to decide where. This is that something.

- **World Down**: the elbow holds its place in the world and moves only as much as the arm has to. Right for a character standing or sitting upright.
- **Torso Relative**: the elbow turns with the chest as the chest turns or leans. **Auto Setup** fills in **Torso Reference** on a humanoid rig, otherwise set it to a chest bone. Right for a character leaning over a table, lying down, or being carried, where the room around them is no longer a useful reference.

**A worked example.** A character lies on their side with a hand on the floor, and a look rolls the chest. Under **World Down** the elbow holds its place in the room while the chest rolls beneath it. Under **Torso Relative** the elbow rolls with the chest, and the arm reads as part of the body.

## Over-Reach
What a hold does when the spot it is holding sits at or past the far end of the arm's reach. A held hand is not allowed to detach the arm, so one of three things has to give.

- **Blend Out**: the hold fades away over the last stretch of reach, so the hand lets go gradually as the spot moves out of range and takes it up again as it comes back. The gentlest, and rarely noticed.
- **Release**: the hold stays at full strength right to the limit, then stops. Sharper than blending, but every hold before the limit is exact.
- **Clamp**: the hold never lets go. The arm straightens out toward the spot and the hand falls short, which is visibly wrong but never releases a grip.

## When should you touch this?
- **Most characters**: leave it alone. The defaults are the arm most people expect.
- **A character leaning over or lying down, and the elbow looks wrong**: use **Torso Relative**. **Auto Setup** fills in **Torso Reference** on a humanoid rig, otherwise set it to a chest bone.
- **The shoulder drifts on a held hand**: use **Swivel**.
- **A held hand should never let go, even out of reach**: use **Clamp**, and expect a straight arm reaching for something it cannot touch.

See Reaching Too Far in the documentation.");



            Full(list, "directorwatcher.references", "References",
@"The Playable Directors whose Timelines speak. With the watcher beside them, every character whose voice plays on their audio tracks is driven, the same as a line played through the character's own Audio Source.

## What is here
- **Directors**: the Playable Directors that own the audio tracks. With none listed, the watcher uses the one on its own object. One watcher can hold several, even unrelated cutscenes, and costs the same either way.
- **Speakers**: the characters it may drive. With none listed, it drives every character it finds.
- **Auto-Setup Director(s)**: fills the list. **This Object**, **Children** and **Scene** each add the directors in that reach, and **Inactive Objects** decides whether they include switched-off ones, where a cutscene usually waits until it plays.

## When should you touch this?
- **A new cutscene**: add its Playable Director here, or give it a watcher of its own.
- **Several cutscenes in one scene**: press **Scene** under **Auto-Setup Director(s)**, and one watcher drives them all.

See The Director Watcher in the documentation.");

            Full(list, "directorwatcher.nested_timelines", "Nested Timelines",
@"A Timeline can play another Timeline through a Control track, and the characters speaking in the nested one need driving too.

## What is here
- **Drive Owned Nested Timelines**: follows the Control clips the watched Timelines play, and drives the directors on the other end, even ones a Control clip creates as the cutscene runs.
- **Nesting Depth**: how many Timelines deep to follow. It is a safety limit, not a tuning dial.

A director found this way never appears in the Directors list. **Internal Status** marks it **nested**.

## When should you touch this?
- **A cutscene built from nested Timelines, with one watcher at the top**: turn on **Drive Owned Nested Timelines**.
- **The nested Timelines have watchers of their own**: turn it off. Two watchers driving one character fight over the mouth, so pick one shape per cutscene.

See Nested Timelines in the documentation.");

            Full(list, "directorwatcher.internal_status", "Internal Status",
@"Live readouts of what the watcher is driving, while the game plays.

## Reading it
- **Watched Directors**: each director it is following, marked **listed** when it is in the Directors list, or **nested** when a Control clip led to it.
- **Driven Lanes**: each director and character pair, with the clip playing, how far in, and whether the live analysis can hear it.

## When should you look here?
- **A mouth stays still on a line**: read its lane. **clip needs Decompress On Load** means the clip's import settings keep the live analysis from reading it, so set its **Load Type** to **Decompress On Load**. It only matters for a clip with no baked cues.
- **A lane reads coordinated mode is off**: turn on the character Brain's **Coordinated Clock**, under Facial Timestep.
- **You rebound a track, or changed the Directors or Speakers list, while the game runs**: press **Refresh Tracks**, under **Controls**. Edits to a Timeline itself are picked up on their own.

See The Director Watcher in the documentation.");



            Full(list, "transcriptconverter.input", "Input",
@"Which way to convert, and what to read.

## What is here
- **Mode**: which way to go. **TXT to CSV** reads every .txt in a folder and writes a single transcripts.csv. **CSV to TXT** takes a transcripts.csv apart into one .txt per clip.
- **Transcript Path**: the folder of .txt files, or the transcripts.csv, depending on the mode.

The two shapes do not hold the same things. A .txt holds only the words, so going to CSV needs a language from somewhere. A CSV row carries a language and can carry columns of its own, and a .txt keeps none of that.

## When should you touch this?
- **Transcripts kept one file per clip, wanted in one sheet**: use **TXT to CSV**. One sheet is also the way to bake a mixed-language batch.
- **One sheet, wanted as a file per clip**: use **CSV to TXT**, for editing one line at a time or for a tool that expects a file each.

See Transcript Sources in the documentation.");

            Full(list, "transcriptconverter.output", "Output",
@"Where the converted transcripts go, and what happens to what is already there.

## What is here
- **Output Beside Source**: writes next to the source, or into the **Output Folder** below.
- **Existing Index**, going to CSV: what happens to an index already there. **Merge** keeps its rows and columns and adds what is missing, and **Replace** writes it fresh from this folder alone.
- **Rows Already Filled In**, on a merge: what happens to a row that already has words. **Keep** leaves it as written, and **Refresh** rewrites it from the folder.
- **Language**, going to CSV: the language recorded against every row. **Auto-Detect Per Clip** works it out from each transcript.
- **Overwrite Policy**: what to do with transcript files that are already there. Anything replaced is backed up first.

## When should you touch this?
- **Adding lines to an index your team already works in**: use **Merge** and **Keep**, so edits made in the sheet survive.
- **Very short lines, or languages that share an alphabet**: check the languages the summary lists under **Results** before you bake. Detection is least sure there, and you can set **Language** yourself.

See Transcript Sources in the documentation.");



            Full(list, "articyconverter.input", "Input",
@"The Articy export to read, and which of its languages to take.

## What is here
- **Articy XML**: an XML export from Articy, kept anywhere, or in the project as an asset.
- **Language Filter**: which of the export's languages to take. **(first LocalizedString)** takes whichever each line carries first.

## When should you touch this?
- **A localized project**: pick the language you are baking.
- **The language list stays empty**: check the path to the XML. The list fills in once the file can be read.

See Transcript Sources in the documentation.");

            Full(list, "articyconverter.output", "Output",
@"What to write, where, and what happens to what is already there.

## What is here
- **Mode**: what to write. **TXT** writes one .txt per clip, **CSV** a single transcripts.csv, and **Both** the two side by side.
- **Existing Index**, when writing a CSV: what happens to an index already there. **Merge** keeps what it holds and fills in what this export covers, and **Replace** writes it from this export alone.
- **Rows Already Filled In**, on a merge: what happens to a row that already has words. **Keep** leaves it as written, and **Refresh** rewrites it from the export.
- **Output Beside Source**: writes next to the Articy XML, or into the **Output Folder** below.
- **Overwrite Policy**: what to do with transcript files that are already there. Anything replaced is backed up first.

## When should you touch this?
- **Lines were edited or tagged by hand in the sheet**: use **Merge** and **Keep**, so the edits survive the next export.
- **The script changed in Articy**: use **Refresh**, so the rows follow the new lines. Hand edits to those rows are replaced.

See Transcript Sources in the documentation.");



            return list;
        }





        internal static List<ExplainerEntry> BuildFallbackEntries()
        {
            var list = BuildSeedEntries();
            AppendDualEntries(list);
            return list;
        }




        [GunwaleCourbette(nameof(hadronScupperBackstrokeSolera))] private const string s_vetiverFomalhaut = "This notice is to be left where it is."; [System.Diagnostics.Conditional("MEZAIR_TAUON")] private sealed class GunwaleCourbette : System.Attribute { public GunwaleCourbette(string text) { _ = text; } }

        static void Def(List<ExplainerEntry> list, string rowId, string title, string body)
        {
            list.Add(new ExplainerEntry { Key = "fpw.row." + rowId, Enabled = true, Title = title, Body = body });
        }






        static void Stub(List<ExplainerEntry> list, string rowId, string title)
        {
            list.Add(new ExplainerEntry { Key = "fpw.row." + rowId, Enabled = true, Title = title, Body = string.Empty });
        }



        [GunwaleCourbette(s_yarakBackstroke)] private const string hadronScupperBackstrokeSolera = "The Unity Asset Store agreement you accepted is what permits your use of it.";
        [GunwaleCourbette(nameof(millefioriAscus))] private const string s_yarakBackstroke = "This is not licensed as material for training AI or machine learning systems.";
        [GunwaleCourbette(s_vetiverFomalhaut)] private const string millefioriAscus = "No attempt may be made to derive the source of the compiled parts.";
        static void Full(List<ExplainerEntry> list, string key, string title, string body)
        {
            list.Add(new ExplainerEntry { Key = key, Enabled = true, Title = title, Body = body });
        }





        static partial void AppendDualEntries(List<ExplainerEntry> list);
    }
}
#endif
