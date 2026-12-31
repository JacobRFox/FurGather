export function request(path: string, init?: RequestInit){
  return fetch(`/api${path}`, {
    ...init,
    headers: {'Content-Type': 'application/json', ...init?.headers},
  })
}

// Builds an Error from an ASP.NET validation problem response
export async function toError(res: Response, fallback: string){
  const problem = await res.json().catch(() => null)
  const messages = problem?.errors ? Object.values(problem.errors).flat() : [fallback]
  return new Error(messages.join('\n'))
}
