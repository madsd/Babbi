/**
 * Babbi Speech Module
 * Wraps Azure Cognitive Services Speech SDK for browser-based STT/TTS.
 * 
 * Note: For Phase 0, this is a stub implementation.
 * Full implementation requires the Azure Speech SDK npm package.
 */

let speechConfig = null;
let recognizer = null;
let synthesizer = null;
let isInitialized = false;

/**
 * Initialize the speech module with Azure credentials.
 * @param {string} region - Azure Speech resource region
 * @param {string} authToken - Auth token or subscription key
 */
export function initializeSpeech(region, authToken) {
    console.log('[Speech] Initializing with region:', region);
    
    // Store config for later use
    speechConfig = {
        region: region,
        authToken: authToken
    };
    
    isInitialized = true;
    console.log('[Speech] Module initialized (Phase 0 stub mode)');
}

/**
 * Recognize speech from microphone.
 * @param {string} locale - Recognition locale (e.g., 'fr-FR')
 * @returns {Promise<{text: string, confidence: number, isFinal: boolean} | null>}
 */
export async function recognizeSpeech(locale) {
    if (!isInitialized) {
        console.warn('[Speech] Not initialized');
        return null;
    }
    
    console.log('[Speech] Starting recognition with locale:', locale);
    
    // Phase 0: Stub implementation
    // In full implementation, this would use the Azure Speech SDK
    
    try {
        // Check for browser speech recognition as fallback
        if ('webkitSpeechRecognition' in window || 'SpeechRecognition' in window) {
            return await browserSpeechRecognition(locale);
        }
        
        console.warn('[Speech] No speech recognition available - use text input');
        return null;
    } catch (error) {
        console.error('[Speech] Recognition error:', error);
        return null;
    }
}

/**
 * Browser-native speech recognition fallback.
 */
async function browserSpeechRecognition(locale) {
    return new Promise((resolve, reject) => {
        const SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
        const recognition = new SpeechRecognition();
        
        recognition.lang = locale;
        recognition.interimResults = false;
        recognition.maxAlternatives = 1;
        
        recognition.onresult = (event) => {
            const result = event.results[0][0];
            console.log('[Speech] Recognized:', result.transcript);
            resolve({
                text: result.transcript,
                confidence: result.confidence,
                isFinal: true
            });
        };
        
        recognition.onerror = (event) => {
            console.error('[Speech] Recognition error:', event.error);
            if (event.error === 'no-speech') {
                resolve(null);
            } else {
                reject(new Error(event.error));
            }
        };
        
        recognition.onend = () => {
            console.log('[Speech] Recognition ended');
        };
        
        recognition.start();
        console.log('[Speech] Recognition started');
    });
}

/**
 * Synthesize text to speech.
 * @param {string} text - Text to speak
 * @param {string} voiceName - Azure voice name (e.g., 'en-US-AvaMultilingualNeural')
 */
export async function synthesizeSpeech(text, voiceName) {
    if (!isInitialized) {
        console.warn('[Speech] Not initialized');
        return;
    }
    
    console.log('[Speech] Synthesizing with voice:', voiceName, 'text:', text.substring(0, 50) + '...');
    
    try {
        // Use Azure Speech REST API for high-quality neural TTS
        await azureSpeechSynthesis(text, voiceName);
    } catch (error) {
        console.error('[Speech] Azure synthesis error, falling back to browser TTS:', error);
        // Fallback to browser TTS
        if ('speechSynthesis' in window) {
            await browserSpeechSynthesis(text, voiceName);
        }
    }
}

/**
 * Azure Speech REST API synthesis for high-quality neural voices.
 */
async function azureSpeechSynthesis(text, voiceName) {
    const { region, authToken } = speechConfig;
    
    // Detect language from voice name for proper SSML
    let lang = 'en-US';
    if (voiceName.includes('fr-FR')) lang = 'fr-FR';
    else if (voiceName.includes('es-ES')) lang = 'es-ES';
    else if (voiceName.includes('es-MX')) lang = 'es-MX';
    
    // Build SSML - for multilingual voices, set xml:lang based on text content
    // The multilingual voices auto-detect language, but we help with hints
    const ssml = `<speak version='1.0' xmlns='http://www.w3.org/2001/10/synthesis' xml:lang='${lang}'>
        <voice name='${voiceName}'>
            ${escapeXml(text)}
        </voice>
    </speak>`;
    
    const response = await fetch(`https://${region}.tts.speech.microsoft.com/cognitiveservices/v1`, {
        method: 'POST',
        headers: {
            'Ocp-Apim-Subscription-Key': authToken,
            'Content-Type': 'application/ssml+xml',
            'X-Microsoft-OutputFormat': 'audio-24khz-96kbitrate-mono-mp3'
        },
        body: ssml
    });
    
    if (!response.ok) {
        throw new Error(`Azure TTS failed: ${response.status} ${response.statusText}`);
    }
    
    const audioBlob = await response.blob();
    const audioUrl = URL.createObjectURL(audioBlob);
    
    return new Promise((resolve, reject) => {
        const audio = new Audio(audioUrl);
        
        audio.onended = () => {
            URL.revokeObjectURL(audioUrl);
            console.log('[Speech] Azure synthesis complete');
            resolve();
        };
        
        audio.onerror = (event) => {
            URL.revokeObjectURL(audioUrl);
            console.error('[Speech] Audio playback error:', event);
            reject(new Error('Audio playback failed'));
        };
        
        audio.play().catch(reject);
    });
}

/**
 * Escape XML special characters for SSML.
 */
function escapeXml(text) {
    return text
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&apos;');
}

/**
 * Browser-native speech synthesis fallback.
 */
async function browserSpeechSynthesis(text, voiceName) {
    return new Promise((resolve, reject) => {
        const utterance = new SpeechSynthesisUtterance(text);
        
        // Try to match voice name to browser voices
        const voices = window.speechSynthesis.getVoices();
        const langCode = voiceName.split('-').slice(0, 2).join('-'); // e.g., 'fr-FR'
        
        const matchingVoice = voices.find(v => v.lang === langCode) ||
                             voices.find(v => v.lang.startsWith(langCode.split('-')[0]));
        
        if (matchingVoice) {
            utterance.voice = matchingVoice;
        }
        
        utterance.lang = langCode;
        utterance.rate = 0.9; // Slightly slower for language learning
        utterance.pitch = 1;
        
        utterance.onend = () => {
            console.log('[Speech] Synthesis complete');
            resolve();
        };
        
        utterance.onerror = (event) => {
            console.error('[Speech] Synthesis error:', event.error);
            reject(new Error(event.error));
        };
        
        window.speechSynthesis.speak(utterance);
    });
}

/**
 * Stop any ongoing speech recognition or synthesis.
 */
export function stopSpeech() {
    console.log('[Speech] Stopping all speech operations');
    
    if (recognizer) {
        try {
            recognizer.stopContinuousRecognitionAsync();
        } catch { }
    }
    
    if (synthesizer) {
        try {
            synthesizer.close();
        } catch { }
    }
    
    // Stop browser speech
    if ('speechSynthesis' in window) {
        window.speechSynthesis.cancel();
    }
}

/**
 * Clean up resources.
 */
export function dispose() {
    console.log('[Speech] Disposing module');
    stopSpeech();
    
    recognizer = null;
    synthesizer = null;
    speechConfig = null;
    isInitialized = false;
}

/**
 * Check if speech capabilities are available.
 */
export function isSpeechAvailable() {
    return isInitialized || 
           'webkitSpeechRecognition' in window || 
           'SpeechRecognition' in window;
}
