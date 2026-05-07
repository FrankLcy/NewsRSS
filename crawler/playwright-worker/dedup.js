import crypto from 'node:crypto';

export class UrlBloomFilter {
  constructor(size = 100000) {
    this.size = size;
    this.bits = new Uint8Array(size);
  }

  #hash(input, seed) {
    const h = crypto.createHash('sha1').update(`${seed}:${input}`).digest();
    return h.readUInt32BE(0) % this.size;
  }

  has(url) {
    const idx1 = this.#hash(url, 17);
    const idx2 = this.#hash(url, 31);
    return this.bits[idx1] === 1 && this.bits[idx2] === 1;
  }

  add(url) {
    const idx1 = this.#hash(url, 17);
    const idx2 = this.#hash(url, 31);
    this.bits[idx1] = 1;
    this.bits[idx2] = 1;
  }
}

export function simHash(text) {
  const tokens = text.toLowerCase().split(/\s+/).filter(Boolean);
  const vector = new Array(64).fill(0);

  for (const token of tokens) {
    const hash = crypto.createHash('sha1').update(token).digest();
    for (let i = 0; i < 64; i++) {
      const byte = hash[Math.floor(i / 8)];
      const bit = (byte >> (i % 8)) & 1;
      vector[i] += bit ? 1 : -1;
    }
  }

  return vector.map((v) => (v > 0 ? '1' : '0')).join('');
}

export function hammingDistance(a, b) {
  let d = 0;
  for (let i = 0; i < a.length; i++) if (a[i] !== b[i]) d++;
  return d;
}
