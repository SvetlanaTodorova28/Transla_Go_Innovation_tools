from fastapi import FastAPI
from app.routes.transcribe_route import router as transcribe_router

app = FastAPI(title="Whisper FastAPI")


app.include_router(transcribe_router, prefix="/api/transcribe")
