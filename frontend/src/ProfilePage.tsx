import { useState, type FormEvent} from 'react';
import { Avatar, FileButton, Alert, Button, Container, Paper, Stack, TextInput, Title } from '@mantine/core';
import { updateProfile, uploadAvatar, type Profile} from './api/auth'

type Props = { profile: Profile, onSaved: () => Promise<void>} 

export default function ProfilePage({profile, onSaved}: Props){
  const [form, setForm] = useState<Profile>({
    displayName: profile.displayName ?? '',
    email: profile.email ?? '',
    profilePictureUrl: profile.profilePictureUrl ?? '',
    city: profile.city ?? '',
    state: profile.state ?? '',
    country: profile.country ?? '',
  })
  const [error, setError] = useState<string | null>(null)
  const [saved, setSaved] = useState(false)
  const [loading, setLoading] = useState(false)

  function field(name: keyof Profile){
    return {
      value: form[name],
      onChange: (event: FormEvent<HTMLInputElement>) => {
        setSaved(false)
        setForm({...form, [name]: event.currentTarget.value})
      }
    }
  }

  async function handleSubmit(event: FormEvent){
    event.preventDefault()
    setLoading(true)
    setError(null)
    try {
      await updateProfile(form)
      setSaved(true)
      await onSaved()
    } catch (err) {
      console.error(err)
      setError('Failed to save profile')
    } finally {
      setLoading(false)
    }
  }

  async function handleAvatar(file: File | null){
    if(!file) return;
    setError(null)
    try{
      await uploadAvatar(file);
      await onSaved()
    } catch(err) {
      setError('Filed to upload avatar'+ (err instanceof Error ? ': ' + err.message : ''))
    }
  }

  return (
    <Container size="xs" mt="xl">
      <Paper p="md" shadow="sm">
        <form onSubmit={handleSubmit}>
          <Stack>
            <Title order={2}>Profile</Title>
            {error && <Alert color="red">{error}</Alert>}
            {saved && <Alert color="green">Profile saved</Alert>}
            <Avatar src={form.profilePictureUrl} size={100} radius={50} />
            <FileButton onChange={handleAvatar} accept="image/jpeg, image/png, image/webp">
              {(props) => <Button variant="default" {...props}>Change Photo</Button>}
            </FileButton>
            <TextInput label="Display Name" {...field('displayName')} />
            <TextInput label="Email" {...field('email')} />
            <TextInput label="City" {...field('city')} />
            <TextInput label="State" {...field('state')} />
            <TextInput label="Country" {...field('country')} />
            <Button type="submit" loading={loading}>Save</Button>
          </Stack>
        </form>
      </Paper>
    </Container>
  )
}
