const path = require("node:path");
const fs = require("node:fs/promises");
const { execFileSync } = require("node:child_process");
const esbuild = require("esbuild");

async function generar() {
    const raiz = path.resolve(__dirname, "..");
    const generados = path.join(raiz, "obj", "grpc-web");
    const herramientas = path.dirname(require.resolve("grpc-tools/package.json"));
    const compilador = path.join(herramientas, "bin", "protoc.js");
    const ejecutablePlugin = require("protoc-gen-grpc-web");

    await fs.mkdir(generados, { recursive: true });
    execFileSync(process.execPath, [
        compilador,
        `--proto_path=${path.join(raiz, "Grpc")}`,
        `--proto_path=${path.join(herramientas, "bin")}`,
        `--js_out=import_style=commonjs,binary:${generados}`,
        `--plugin=protoc-gen-grpc-web=${ejecutablePlugin}`,
        `--grpc-web_out=import_style=commonjs,mode=grpcweb:${generados}`,
        "reportes.proto"
    ], { cwd: raiz, stdio: "inherit" });

    await esbuild.build({
        stdin: {
            contents: `const mensajes = require(${JSON.stringify(path.join(generados, "reportes_pb.js"))});
const servicios = require(${JSON.stringify(path.join(generados, "reportes_grpc_web_pb.js"))});
window.SigacReportesGrpc = { ...mensajes, ...servicios };`,
            resolveDir: raiz
        },
        bundle: true,
        minify: true,
        legalComments: "eof",
        outfile: path.join(raiz, "wwwroot", "js", "generados", "reportes-grpc.js"),
        platform: "browser",
        target: ["es2020"]
    });

    const destinoSignalR = path.join(raiz, "wwwroot", "lib", "signalr");
    const origenSignalR = path.join(raiz, "node_modules", "@microsoft", "signalr");
    await fs.mkdir(destinoSignalR, { recursive: true });
    await fs.copyFile(path.join(origenSignalR, "dist", "browser", "signalr.min.js"),
        path.join(destinoSignalR, "signalr.min.js"));
    await fs.copyFile(path.join(raiz, "Scripts", "licencias", "SignalR.txt"),
        path.join(destinoSignalR, "LICENSE.txt"));
    await fs.copyFile(path.join(raiz, "node_modules", "google-protobuf", "LICENSE.md"),
        path.join(raiz, "wwwroot", "js", "generados", "Google.Protobuf.LICENSE.txt"));
    await fs.copyFile(path.join(raiz, "node_modules", "google-protobuf", "LICENSE-asserts.md"),
        path.join(raiz, "wwwroot", "js", "generados", "Apache-2.0.LICENSE.txt"));
    const codigoGrpc = await fs.readFile(require.resolve("grpc-web"), "utf8");
    const avisosGrpc = [...codigoGrpc.matchAll(/\/\*([\s\S]*?)\*\//g)]
        .map(coincidencia => coincidencia[1].trim())
        .filter(comentario => /copyright|SPDX-License-Identifier/i.test(comentario));
    await fs.writeFile(path.join(raiz, "wwwroot", "js", "generados", "gRPC-Web.NOTICE.txt"),
        `grpc-web ${require("grpc-web/package.json").version}\n\n${avisosGrpc.join("\n\n")}\n`);
    console.log("Clientes gRPC-Web y SignalR generados en wwwroot.");
}

generar().catch(error => {
    console.error(error);
    process.exitCode = 1;
});
