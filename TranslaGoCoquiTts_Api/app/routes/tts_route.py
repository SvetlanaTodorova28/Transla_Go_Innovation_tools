from fastapi import APIRouter, HTTPException
from pydantic import BaseModel
import tempfile
import subprocess
import shutil

from app.config.tts_model_mapping import LANGUAGE_TO_MODEL

router = APIRouter()

class TTSRequest(BaseModel):
    text: str
    language: str

@router.post("/")
async def synthesize_text(req: TTSRequest):

    tts_executable = shutil.which("tts")
    if not tts_executable:
        raise RuntimeError("❌ 'tts' executable not found in PATH. Check your virtual environment.")

    try:
        model_name = LANGUAGE_TO_MODEL.get(req.language.lower())
        if not model_name:
            raise HTTPException(status_code=400, detail=f"Unsupported language code: {req.language}")

        with tempfile.NamedTemporaryFile(suffix=".wav", delete=False) as tmp:
            output_path = tmp.name

        command = [
            "tts",
            "--text", req.text,
            "--model_name", model_name,
            "--out_path", output_path
        ]

        result = subprocess.run(command, capture_output=True, text=True)

        if result.returncode != 0:
            raise HTTPException(status_code=500, detail=result.stderr)

        return {
            "message": "Synthesis successful",
            "audio_path": output_path
        }

    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))