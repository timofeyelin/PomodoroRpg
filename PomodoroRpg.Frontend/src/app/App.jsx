import { Box, Container, Stack } from '@chakra-ui/react'
import { useState } from 'react'
import './App.css'
import { HomePage } from '../pages/Homepage/Homepage'
import { Session } from '../pages/Homepage/Session'
function App() {
  const [stats, setStats] = useState({
    pomodoros: 0,
    focusMinutes: 0,
    tasksCompleted: 0,
  })

  return (
    <Box bg="gray.50" minH="100vh" _dark={{ bg: 'gray.900' }}>
      <Container maxW="6xl" py={8}>
        <Stack spacing={8}>
          <HomePage stats={stats} />
          <Session onStatsChange={setStats} />
        </Stack>
      </Container>
    </Box>
  )
}

export default App
