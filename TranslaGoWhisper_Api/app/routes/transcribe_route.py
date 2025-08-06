from fastapi import APIRouter, UploadFile, File, HTTPException
import whisper
import tempfile

router = APIRouter()

model = whisper.load_model("turbo")

@router.post("/audio")
async def transcribe_audio(audio: UploadFile = File(...)):
    if not audio.filename.endswith(".wav"):
        raise HTTPException(status_code=400, detail="Only .wav files are supported.")

    try:
        with tempfile.NamedTemporaryFile(delete=True, suffix=".wav") as tmp:
            contents = await audio.read()
            tmp.write(contents)
            tmp.flush()

            result = model.transcribe(tmp.name)
            print("Whisper result:", result)

            no_speech_prob = 0
            if result.get("segments") and len(result["segments"]) > 0:
                no_speech_prob = result["segments"][0].get("no_speech_prob", 0)

            if (
                result["text"].strip() == "" or
                len(result.get("segments", [])) == 0 or
                no_speech_prob > 0.8
            ):
                raise HTTPException(status_code=422, detail="No speech detected in audio.")

            return {
                "text": result["text"],
                "language": result["language"]
            }

    except HTTPException:
        raise
    except Exception as e:
        raise HTTPException(status_code=500, detail=f"Unexpected error: {str(e)}")
