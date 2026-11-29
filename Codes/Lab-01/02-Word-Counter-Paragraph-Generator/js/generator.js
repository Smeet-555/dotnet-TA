// Paragraph generator functionality for TextLab

window.ParagraphGenerator = class ParagraphGenerator {
    constructor() {
        this.templates = {
            general: [
                "The concept of {topic} has gained significant attention in recent years. Many experts believe that understanding this subject is crucial for {outcome}. Research shows that people who engage with {topic} tend to experience {benefit}. This trend continues to grow as more individuals recognize its importance.",
                "When considering {topic}, it's essential to look at various perspectives. Different approaches can lead to different results, and finding the right balance is key. Studies indicate that successful implementation of {topic} requires careful planning and {action}. The impact of these decisions can be far-reaching.",
                "The relationship between {topic} and {related} has been studied extensively. Evidence suggests that these factors are interconnected in ways we're only beginning to understand. As we continue to explore this connection, new opportunities for {improvement} emerge. This field of study offers promising avenues for future research.",
                "In today's fast-paced world, {topic} plays a vital role in our daily lives. From professional settings to personal development, its influence is undeniable. Those who prioritize {topic} often report higher levels of {satisfaction}. The key is to find sustainable ways to incorporate it into our routines.",
                "Understanding {topic} requires a multifaceted approach. It's not just about {aspect1} or {aspect2}, but how these elements work together. By taking a holistic view, we can better appreciate the complexity and potential of {topic}. This comprehensive understanding leads to more effective {solutions}."
            ],
            professional: [
                "The strategic implementation of {topic} is essential for organizational success. Industry leaders recognize that a systematic approach to {topic} drives measurable results. Best practices suggest integrating {topic} into core business processes to maximize {ROI}. This alignment ensures sustainable growth and competitive advantage.",
                "Effective management of {topic} requires a data-driven methodology. Organizations that leverage analytics to optimize {topic} see significant improvements in {metric}. The key is to establish clear KPIs and monitor performance consistently. This evidence-based approach enables informed decision-making and continuous improvement.",
                "In the current business landscape, {topic} has emerged as a critical success factor. Companies that excel in {topic} demonstrate superior {performance} and market positioning. Strategic investment in this area yields long-term benefits and strengthens organizational {capability}. Forward-thinking leaders prioritize these initiatives.",
                "The integration of {topic} into operational frameworks enhances efficiency and productivity. Cross-functional collaboration is essential for successful implementation. By aligning {topic} with organizational objectives, companies can achieve {excellence} in their respective markets. This strategic alignment drives innovation and competitive differentiation.",
                "Professional development in {topic} is increasingly important for career advancement. Continuous learning and skill enhancement in this area position professionals for {success}. Industry standards continue to evolve, making ongoing education in {topic} a strategic investment. This commitment to growth delivers tangible professional benefits."
            ],
            educational: [
                "Learning about {topic} provides students with foundational knowledge that extends beyond the classroom. Educational research demonstrates that engaging with {topic} develops critical thinking and {skills}. Teachers who incorporate innovative methods for teaching {topic} see improved student {engagement}. This pedagogical approach fosters deeper understanding and retention.",
                "The study of {topic} offers valuable insights into how we understand the world around us. By exploring {topic}, students develop analytical abilities and {perspective}. Educational institutions that emphasize {topic} in their curriculum prepare learners for future {challenges}. This comprehensive educational approach builds essential competencies.",
                "Effective instruction in {topic} requires a student-centered approach. Educators who adapt their teaching methods to individual learning styles see better outcomes in {mastery}. The goal is not just to teach facts about {topic}, but to inspire curiosity and {inquiry}. This educational philosophy transforms how students engage with the subject matter.",
                "Assessment in {topic} should measure both knowledge acquisition and practical application. Traditional testing methods can be complemented with project-based learning to demonstrate true understanding of {topic}. This multifaceted assessment approach provides a more complete picture of student {competency}. Educational best practices support this comprehensive evaluation strategy.",
                "The interdisciplinary nature of {topic} makes it valuable across various academic domains. Students who connect {topic} to other subjects develop a more integrated worldview. This cross-curricular approach enhances learning outcomes and prepares students for {interdisciplinary} work. Education that embraces these connections enriches the overall learning experience."
            ],
            creative: [
                "The essence of {topic} reveals itself in unexpected moments. Like a canvas waiting for paint, {topic} holds infinite possibilities for {expression}. Those who approach it with an open mind discover new dimensions of {creativity}. The journey through {topic} is as important as the destination, each step revealing something unique.",
                "Imagine a world where {topic} transforms everything it touches. The boundaries between reality and possibility blur, creating spaces where {imagination} flourishes. In this realm, {topic} becomes a catalyst for extraordinary {experiences}. The ordinary becomes extraordinary through the lens of creative exploration.",
                "The dance of {topic} weaves through the fabric of our lives, leaving traces of {inspiration} wherever it goes. Like a melody that lingers after the music ends, {topic} resonates with a deeper {meaning}. Those who tune into this frequency discover hidden harmonies and unexpected {connections}.",
                "Every encounter with {topic} is an invitation to see differently. The familiar becomes strange, the strange becomes familiar, and {wonder} emerges from the intersection. This creative journey through {topic} opens doors to {discovery} that might otherwise remain closed. The key is to remain curious and receptive.",
                "The poetry of {topic} speaks in whispers and shouts, sometimes simultaneously. It invites us to listen with our hearts as well as our minds, to feel the {rhythm} beneath the surface. In this space of creative engagement, {topic} becomes a mirror reflecting our deepest {aspirations}. The result is a transformative experience."
            ],
            informative: [
                "{topic} represents a significant development in its field. Understanding its key components helps explain why it matters. Research indicates that {topic} influences various aspects of {domain}. This overview provides essential information for those seeking to understand its implications and applications.",
                "The fundamental principles of {topic} can be broken down into several key areas. Each aspect contributes to the overall understanding of how {topic} functions. By examining these elements individually and collectively, we gain insight into the {mechanisms} at play. This systematic approach clarifies complex concepts.",
                "Recent developments in {topic} have expanded our knowledge considerably. New findings shed light on previously misunderstood aspects of {topic}. These advances have practical implications for {application} in various contexts. Staying informed about these developments is crucial for anyone working in this area.",
                "The impact of {topic} extends beyond its immediate applications. Secondary effects and long-term consequences shape how {topic} influences broader systems. Understanding these ripple effects provides a more comprehensive view of its {significance}. This holistic perspective is essential for informed decision-making.",
                "Common misconceptions about {topic} can lead to confusion. Clarifying these misunderstandings helps establish a more accurate understanding. Evidence-based information about {topic} reveals both its capabilities and limitations. Dispelling myths through factual information promotes better {comprehension} and practical application."
            ]
        };

        this.placeholders = {
            topic: ['innovation', 'technology', 'sustainability', 'collaboration', 'growth', 'strategy', 'development', 'communication', 'leadership', 'creativity'],
            outcome: ['success', 'progress', 'improvement', 'advancement', 'achievement', 'excellence'],
            benefit: ['positive outcomes', 'better results', 'enhanced performance', 'greater satisfaction', 'improved wellbeing'],
            action: ['execution', 'implementation', 'planning', 'coordination', 'management'],
            related: ['performance', 'efficiency', 'productivity', 'quality', 'innovation'],
            improvement: ['optimization', 'enhancement', 'development', 'progress'],
            aspect1: ['planning', 'execution', 'analysis'],
            aspect2: ['strategy', 'implementation', 'evaluation'],
            solutions: ['outcomes', 'results', 'achievements'],
            ROI: ['return on investment', 'value creation', 'cost efficiency'],
            metric: ['performance', 'productivity', 'profitability'],
            performance: ['operational excellence', 'market leadership', 'competitive advantage'],
            capability: ['capacity', 'competence', 'strengths'],
            success: ['advancement', 'growth', 'achievement'],
            skills: ['problem-solving', 'analytical abilities', 'critical thinking'],
            engagement: ['participation', 'interest', 'motivation'],
            perspective: ['understanding', 'insight', 'viewpoint'],
            challenges: ['opportunities', 'demands', 'requirements'],
            mastery: ['competence', 'proficiency', 'expertise'],
            inquiry: ['curiosity', 'exploration', 'investigation'],
            competency: ['ability', 'skill', 'knowledge'],
            interdisciplinary: ['collaborative', 'integrated', 'multifaceted'],
            expression: ['creativity', 'artistry', 'innovation'],
            creativity: ['imagination', 'originality', 'inventiveness'],
            imagination: ['possibility', 'wonder', 'inspiration'],
            experiences: ['discoveries', 'adventures', 'journeys'],
            inspiration: ['ideas', 'thoughts', 'feelings'],
            meaning: ['purpose', 'significance', 'depth'],
            connections: ['relationships', 'patterns', 'links'],
            wonder: ['awe', 'curiosity', 'amazement'],
            discovery: ['insight', 'realization', 'understanding'],
            aspirations: ['dreams', 'hopes', 'ambitions'],
            domain: ['the field', 'the industry', 'the discipline'],
            mechanisms: ['processes', 'systems', 'operations'],
            application: ['use', 'implementation', 'practice'],
            significance: ['importance', 'impact', 'relevance'],
            comprehension: ['understanding', 'knowledge', 'awareness']
        };
    }

    generate(paragraphCount, sentencesPerParagraph, style) {
        const paragraphs = [];
        const templates = this.templates[style] || this.templates.general;

        for (let i = 0; i < paragraphCount; i++) {
            const template = templates[i % templates.length];
            const paragraph = this.fillTemplate(template);
            paragraphs.push(paragraph);
        }

        return paragraphs.join('\n\n');
    }

    fillTemplate(template) {
        let filled = template;
        const matches = template.match(/\{(\w+)\}/g) || [];

        matches.forEach(match => {
            const key = match.slice(1, -1);
            const options = this.placeholders[key] || this.placeholders.topic;
            const value = options[Math.floor(Math.random() * options.length)];
            filled = filled.replace(match, value);
        });

        return filled;
    }
}
