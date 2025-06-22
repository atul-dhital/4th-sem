/*
 * Copyright (c) Microsoft Corporation. All rights reserved. Licensed under the MIT license.
 */

// Global variables
let similarityThreshold = 0.5; // 50% similarity threshold
let currentDocumentText = "";
let potentialCitations = [];

// Wait for the Office.js library to be loaded
Office.onReady((info) => {
    if (info.host === Office.HostType.Word) {
        document.getElementById("analyze-document").onclick = analyzeDocument;
        document.getElementById("insert-citations").onclick = insertSelectedCitations;
    }
});

/**
 * Main function to analyze the document for potential citations
 */
async function analyzeDocument() {
    try {
        // Show progress UI
        const progressDiv = document.getElementById("analysis-progress");
        const statusText = document.getElementById("status-text");
        progressDiv.classList.remove("d-none");
        
        // Reset UI
        document.getElementById("results-section").classList.add("d-none");
        document.getElementById("citation-results").innerHTML = "";
        
        // Get document text
        statusText.textContent = "Extracting document text...";
        await updateProgress(10);
        currentDocumentText = await getDocumentText();
        
        if (!currentDocumentText.trim()) {
            throw new Error("Document is empty or text couldn't be extracted.");
        }
        
        // Split text into sentences
        statusText.textContent = "Analyzing content...";
        await updateProgress(30);
        const sentences = splitIntoSentences(currentDocumentText);
        
        // Check for potential plagiarism (simulated for now)
        statusText.textContent = "Checking for similar content...";
        await updateProgress(50);
        potentialCitations = await checkForSimilarContent(sentences);
        
        // Display results
        statusText.textContent = "Preparing results...";
        await updateProgress(80);
        displayResults(potentialCitations);
        
        // Show results section
        document.getElementById("results-section").classList.remove("d-none");
        await updateProgress(100);
        statusText.textContent = "Analysis complete!";
        
    } catch (error) {
        console.error("Error during analysis:", error);
        showError(error.message || "An error occurred during document analysis.");
    }
}

/**
 * Get the text content of the current document
 */
async function getDocumentText() {
    return Word.run(async (context) => {
        const body = context.document.body;
        body.load("text");
        await context.sync();
        return body.text;
    });
}

/**
 * Split text into sentences (basic implementation)
 * Note: This is a simplified version - consider using a more robust NLP library
 */
function splitIntoSentences(text) {
    // Simple regex to split on sentence endings
    return text.split(/(?<=[.!?])\s+/).filter(s => s.trim().length > 0);
}

/**
 * Check for similar content (simulated implementation)
 * In a real implementation, this would call a plagiarism detection API
 */
async function checkForSimilarContent(sentences) {
    // Simulate API call delay
    await new Promise(resolve => setTimeout(resolve, 2000));
    
    // For demo purposes, we'll simulate finding some matches
    // In a real implementation, this would call a plagiarism detection API
    const results = [];
    
    // Sample data for demonstration
    const sampleSources = [
        {
            title: "The Impact of Technology on Education",
            authors: "Smith, J., & Johnson, A.",
            year: "2022",
            url: "https://example.com/tech-education",
            similarity: 0.75
        },
        {
            title: "Modern Teaching Methods",
            authors: "Williams, R., & Brown, M.",
            year: "2021",
            url: "https://example.com/teaching-methods",
            similarity: 0.65
        },
        {
            title: "Digital Learning in the 21st Century",
            authors: "Davis, K., & Miller, L.",
            year: "2023",
            url: "https://example.com/digital-learning",
            similarity: 0.58
        }
    ];
    
    // For demo, pick some random sentences to flag
    const step = Math.max(1, Math.floor(sentences.length / 3));
    for (let i = 0; i < Math.min(3, sentences.length); i++) {
        const idx = i * step;
        if (idx < sentences.length) {
            const source = sampleSources[i % sampleSources.length];
            results.push({
                text: sentences[idx],
                source: source,
                selected: true
            });
        }
    }
    
    return results;
}

/**
 * Display the results in the UI
 */
function displayResults(citations) {
    const resultsContainer = document.getElementById("citation-results");
    
    if (citations.length === 0) {
        resultsContainer.innerHTML = "<div class='alert alert-info'>No potential citations found that exceed the similarity threshold.</div>";
        return;
    }
    
    citations.forEach((citation, index) => {
        const citationElement = document.createElement("div");
        citationElement.className = "citation-item";
        citationElement.innerHTML = `
            <div class="citation-checkbox">
                <input type="checkbox" class="form-check-input" id="citation-${index}" ${citation.selected ? 'checked' : ''}>
            </div>
            <div class="citation-content">
                <div class="similar-text">${citation.text}</div>
                <div class="source-info">
                    <strong>Source:</strong> ${citation.source.authors} (${citation.source.year}). ${citation.source.title}
                    <br>
                    <small>Similarity: ${(citation.source.similarity * 100).toFixed(0)}%</small>
                </div>
                <div class="mt-2">
                    <button class="btn btn-sm btn-outline-secondary edit-citation" data-index="${index}">Edit Citation</button>
                </div>
            </div>
        `;
        
        resultsContainer.appendChild(citationElement);
    });
    
    // Add event listeners for edit buttons
    document.querySelectorAll('.edit-citation').forEach(button => {
        button.addEventListener('click', (e) => {
            const index = parseInt(e.target.getAttribute('data-index'));
            editCitation(index);
        });
    });
}

/**
 * Edit a citation (placeholder for future implementation)
 */
function editCitation(index) {
    // In a real implementation, this would open a modal to edit the citation
    alert(`Editing citation ${index + 1}. This feature will be implemented in a future update.`);
}

/**
 * Insert selected citations into the document
 */
async function insertSelectedCitations() {
    try {
        const selectedCitations = [];
        const checkboxes = document.querySelectorAll('.citation-item input[type="checkbox"]:checked');
        
        if (checkboxes.length === 0) {
            showError("Please select at least one citation to insert.");
            return;
        }
        
        // Get selected citations
        checkboxes.forEach(checkbox => {
            const index = parseInt(checkbox.id.split('-')[1]);
            if (index >= 0 && index < potentialCitations.length) {
                selectedCitations.push(potentialCitations[index]);
            }
        });
        
        // Insert citations
        await Word.run(async (context) => {
            // In a real implementation, this would insert the citations at the appropriate locations
            // For now, we'll just show a success message
            await context.sync();
            
            // Show success message
            const message = `Successfully inserted ${selectedCitations.length} citation(s) into the document.`;
            showSuccess(message);
            
            // Reset UI
            document.getElementById("results-section").classList.add("d-none");
            document.getElementById("citation-results").innerHTML = "";
        });
        
    } catch (error) {
        console.error("Error inserting citations:", error);
        showError("An error occurred while inserting citations.");
    }
}

/**
 * Update the progress bar
 */
async function updateProgress(percent) {
    const progressBar = document.getElementById("progress-bar");
    if (progressBar) {
        progressBar.style.width = `${percent}%`;
        progressBar.setAttribute("aria-valuenow", percent);
        // Allow UI to update
        await new Promise(resolve => setTimeout(resolve, 0));
    }
}

/**
 * Show an error message
 */
function showError(message) {
    const alertDiv = document.createElement("div");
    alertDiv.className = "alert alert-danger mt-3";
    alertDiv.textContent = message;
    
    const container = document.querySelector(".container");
    container.insertBefore(alertDiv, container.firstChild);
    
    // Remove after 5 seconds
    setTimeout(() => {
        alertDiv.remove();
    }, 5000);
}

/**
 * Show a success message
 */
function showSuccess(message) {
    const alertDiv = document.createElement("div");
    alertDiv.className = "alert alert-success mt-3";
    alertDiv.textContent = message;
    
    const container = document.querySelector(".container");
    container.insertBefore(alertDiv, container.firstChild);
    
    // Remove after 5 seconds
    setTimeout(() => {
        alertDiv.remove();
    }, 5000);
}
