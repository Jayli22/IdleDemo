const fs = require("fs");
const path = require("path");
const { chromium } = require("playwright");

const root = __dirname;
const htmlPath = path.join(root, "ui_effect_mockups.html");
const outputDir = path.join(root, "screens");
const fileUrl = "file:///" + htmlPath.replace(/\\/g, "/");

const screens = [
  ["home", "01_home_club_command.png"],
  ["recruit", "02_recruit_center.png"],
  ["roster", "03_roster_management.png"],
  ["teams", "04_squad_builder.png"],
  ["training", "05_training_base.png"],
  ["tournament", "06_tournament_config.png"],
  ["realtime", "07_realtime_battle.png"],
  ["report", "08_report_share.png"],
];

async function main() {
  fs.mkdirSync(outputDir, { recursive: true });
  const browser = await chromium.launch({ headless: true });
  const page = await browser.newPage({
    viewport: { width: 1480, height: 900 },
    deviceScaleFactor: 1,
  });

  await page.goto(fileUrl, { waitUntil: "networkidle" });
  await page.evaluate(async () => {
    if (document.fonts && document.fonts.ready) {
      await document.fonts.ready;
    }
  });

  for (const [id, filename] of screens) {
    const locator = page.locator(`#${id}`);
    await locator.screenshot({
      path: path.join(outputDir, filename),
      animations: "disabled",
    });
  }

  await page.setViewportSize({ width: 1480, height: 2600 });
  await page.screenshot({
    path: path.join(outputDir, "00_ui_effect_contact_sheet.png"),
    fullPage: true,
    animations: "disabled",
  });

  await browser.close();
}

main().catch((error) => {
  console.error(error);
  process.exit(1);
});
