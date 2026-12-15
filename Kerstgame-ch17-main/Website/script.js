console.log("Script started!");

const spriteWidth = 32;
const spriteHeight = 32;

const idleCycle = [0, 1, 2, 0];

const canvas = document.querySelector('.addition-sprite');

if (!canvas) {
    console.error("Canvas not found!");
} else {
    const context = canvas.getContext('2d');
    const image = new Image();

    let frameIndex = 0;

    context.imageSmoothingEnabled = false;

    function drawIdleFrame() {
        const column = idleCycle[frameIndex];

        console.log("Frame:", column);

        context.clearRect(0, 0, canvas.width, canvas.height);

        context.drawImage(
            image,
            column * spriteWidth,
            0,
            spriteWidth,
            spriteHeight,
            0,
            0,
            canvas.width,
            canvas.height
        );

        frameIndex = (frameIndex + 1) % idleCycle.length;
    }

    image.onload = () => {
        console.log("Image loaded!", image.width, image.height);

        drawIdleFrame();

        setInterval(drawIdleFrame, 250);
    };

    image.onerror = () => {
        console.error("Image failed to load!");
    };

    image.src = "./IdleStartGame.png";
}